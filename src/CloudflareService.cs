using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace WindowsIsland
{
    // The state of the newest build of one Workers or Pages project, from Cloudflare's API (api.cloudflare.com, https only).
    // Only read requests, with the token the user created; nothing but the account id, the project name and the token is sent.
    // Off until the user turns it on.
    sealed class CloudflareService
    {
        public event Action<WatchedActivity> Updated;
        public event Action<CloudflareEvent, CloudflareBuild> Notice;
        public event Action<int> Rejected; // The HTTP status when Cloudflare refuses the token or the ids (401, 403, 404), once

        const string Id = "cloudflare";
        static readonly HttpClient Http = Make();
        readonly DispatcherTimer timer, tick;
        CloudflareBuild running;
        string runningTitle = "";
        CloudflareTracker tracker = new CloudflareTracker();
        bool pages, busy, rejected, active;
        string account = "", project = "", workerTag = "";
        int generation;
        static readonly TimeSpan RetryRefused = TimeSpan.FromMinutes(5);
        string refusedToken = ""; // What Cloudflare refused: asked again after a while, or at once when another is typed
        DateTime retryAt;

        static HttpClient Make()
        {
            HttpClient client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(12), MaxResponseContentBufferSize = 4 * 1024 * 1024 };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsIsland");
            return client;
        }

        public CloudflareService(Dispatcher dispatcher)
        {
            timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(30) };
            timer.Tick += (s, e) => Poll();
            tick = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(1) };
            tick.Tick += (s, e) => ShowRunning();
        }

        public void Start(bool usePages, string accountId, string projectName)
        {
            Stop();
            pages = usePages;
            account = (accountId ?? "").Trim();
            project = (projectName ?? "").Trim();
            if (!CloudflareFeed.ValidAccount(account) || !CloudflareFeed.ValidName(project)) return;
            timer.Interval = TimeSpan.FromSeconds(30);
            Poll();
            timer.Start();
        }

        public void Stop()
        {
            generation++;
            timer.Stop();
            tick.Stop();
            running = null;
            if (active) Updated?.Invoke(new WatchedActivity { Id = Id, Gone = true });
            active = false;
            busy = false;
            rejected = false;
            workerTag = "";
            refusedToken = "";
            tracker = new CloudflareTracker();
        }

        async void Poll()
        {
            if (busy) return;
            int mine = generation;
            string token = CloudflareSecrets.LoadToken().Trim();
            if (!CloudflareFeed.ValidToken(token)) return; // Not typed yet: looked at again later
            if (token == refusedToken && DateTime.UtcNow < retryAt) return;
            busy = true;
            CloudflareBuild latest = null;
            int refused = 0;
            bool asPages = pages;
            string who = account, name = project, tag = workerTag;
            await Task.Run(async () =>
            {
                try
                {
                    string url;
                    if (asPages) url = "https://api.cloudflare.com/client/v4/accounts/" + who + "/pages/projects/" + name + "/deployments?per_page=5";
                    else
                    {
                        if (tag.Length == 0)
                        {
                            string scripts = await Get("https://api.cloudflare.com/client/v4/accounts/" + who + "/workers/scripts", token, code => refused = code);
                            if (scripts == null) return;
                            tag = CloudflareFeed.ParseWorkerTag(scripts, name);
                            if (tag.Length == 0) { refused = 404; return; }
                        }
                        url = "https://api.cloudflare.com/client/v4/accounts/" + who + "/builds/workers/" + tag + "/builds";
                    }
                    string json = await Get(url, token, code => refused = code);
                    if (json == null) return;
                    latest = asPages ? CloudflareFeed.ParsePages(json) : CloudflareFeed.ParseWorkers(json);
                }
                catch (Exception)
                {
                    // No connection or an odd answer: tried again later
                }
            });
            if (mine != generation) return; // Stopped or changed while asking (the new run has its own request)
            busy = false;
            if (!asPages) workerTag = refused == 404 ? "" : tag; // A Worker made again has a new tag

            if (refused != 0)
            {
                if (!rejected) { rejected = true; Rejected?.Invoke(refused); }
                refusedToken = token;
                retryAt = DateTime.UtcNow + RetryRefused;
                timer.Interval = TimeSpan.FromSeconds(30);
                return;
            }
            rejected = false;
            refusedToken = "";
            if (latest == null) return;

            CloudflareEvent change = tracker.Next(latest);
            string title = latest.Branch.Length > 0 ? latest.Branch : project;
            string text = CloudflareFeed.Short(latest.Message, 160);
            if (latest.State == CloudflareState.Running)
            {
                active = true;
                running = latest;
                runningTitle = title;
                ShowRunning();
                tick.Start();
                timer.Interval = TimeSpan.FromSeconds(10);
            }
            else
            {
                tick.Stop();
                running = null;
                if (active)
                {
                    string took = latest.Finished > latest.Created ? CloudflareFeed.Duration(latest.Elapsed(DateTime.UtcNow)) : "";
                    if (latest.State == CloudflareState.Success) Updated?.Invoke(new WatchedActivity { Id = Id, App = Strings.MenuCloudflare, Title = title, Text = Lines(took.Length > 0 ? Strings.CloudflareBuildDoneIn(took) : Strings.CloudflareBuildDone, text), Glyph = LocalApi.Glyph("check"), Done = true });
                    else if (latest.State == CloudflareState.Failed) Updated?.Invoke(new WatchedActivity { Id = Id, App = Strings.MenuCloudflare, Title = title, Text = Lines(Strings.CloudflareBuildFailed, text), Glyph = LocalApi.Glyph("error"), Error = true });
                    else Updated?.Invoke(new WatchedActivity { Id = Id, Gone = true });
                    active = false;
                }
                timer.Interval = TimeSpan.FromSeconds(30);
            }
            if (change != CloudflareEvent.None) Notice?.Invoke(change, latest);
        }

        // The status on the first line, the commit message whole on the next
        static string Lines(string status, string message) { return message.Length > 0 ? status + "\n" + message : status; }

        // The running build with how long it has been going, redrawn every second so the clock is live.
        void ShowRunning()
        {
            if (running == null) return;
            string text = CloudflareFeed.Short(running.Message, 160);
            string time = running.Created == DateTime.MinValue ? "" : CloudflareFeed.Duration(running.Elapsed(DateTime.UtcNow));
            string status = time.Length == 0 ? Strings.CloudflareBuilding : Strings.CloudflareBuildingFor(time);
            string line = text.Length > 0 ? status + "\n" + text : status;
            Updated?.Invoke(new WatchedActivity { Id = Id, App = Strings.MenuCloudflare, Title = runningTitle, Text = line, Glyph = LocalApi.Glyph("clock") });
        }

        // Settings' "Test the connection": one look with what is typed. 0 works, 401/403/404 refused, -1 no answer, -2 something missing or not valid.
        public static async Task<int> Test(bool usePages, string accountId, string projectName, string token)
        {
            string who = (accountId ?? "").Trim(), name = (projectName ?? "").Trim(), key = (token ?? "").Trim();
            if (!CloudflareFeed.ValidAccount(who) || !CloudflareFeed.ValidName(name) || !CloudflareFeed.ValidToken(key)) return -2;
            int refused = 0;
            try
            {
                return await Task.Run(async () =>
                {
                    string url;
                    if (usePages) url = "https://api.cloudflare.com/client/v4/accounts/" + who + "/pages/projects/" + name + "/deployments?per_page=1";
                    else
                    {
                        string scripts = await Get("https://api.cloudflare.com/client/v4/accounts/" + who + "/workers/scripts", key, code => refused = code);
                        if (scripts == null) return refused != 0 ? refused : -1;
                        string tag = CloudflareFeed.ParseWorkerTag(scripts, name);
                        if (tag.Length == 0) return 404;
                        url = "https://api.cloudflare.com/client/v4/accounts/" + who + "/builds/workers/" + tag + "/builds";
                    }
                    string json = await Get(url, key, code => refused = code);
                    return json != null ? 0 : refused != 0 ? refused : -1;
                });
            }
            catch (Exception)
            {
                return -1;
            }
        }

        // The body of the answer, or null (the HTTP status of a refusal goes to refused).
        static async Task<string> Get(string url, string token, Action<int> refused)
        {
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using (HttpResponseMessage reply = await Http.SendAsync(request))
                {
                    if (reply.StatusCode == HttpStatusCode.Unauthorized || reply.StatusCode == HttpStatusCode.Forbidden || reply.StatusCode == HttpStatusCode.NotFound)
                    {
                        refused((int)reply.StatusCode);
                        return null;
                    }
                    if (!reply.IsSuccessStatusCode) return null;
                    return await reply.Content.ReadAsStringAsync();
                }
            }
        }
    }
}
