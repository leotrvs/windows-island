using System;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WindowsIsland
{
    enum CloudflareState { Running, Success, Failed, Canceled }

    // One build (Workers Builds) or deployment (Pages), apart from the network so it can be tested.
    sealed class CloudflareBuild
    {
        public string Id = "", Branch = "", Message = "";
        public CloudflareState State = CloudflareState.Running;
        public DateTime Created = DateTime.MinValue, Finished = DateTime.MinValue;

        // How long it ran (finished) or has been running (now), never negative.
        public TimeSpan Elapsed(DateTime nowUtc)
        {
            if (Created == DateTime.MinValue) return TimeSpan.Zero;
            DateTime end = Finished > Created ? Finished : nowUtc;
            return end > Created ? end - Created : TimeSpan.Zero;
        }
    }

    enum CloudflareEvent { None, Started, Done, Failed }

    static class CloudflareFeed
    {
        static readonly Regex AccountId = new Regex("^[0-9a-f]{32}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        static readonly Regex Name = new Regex("^[A-Za-z0-9][A-Za-z0-9._\\-]{0,62}$", RegexOptions.CultureInvariant);

        // What is typed in Settings goes into a URL, so only plain ids and names get through.
        public static bool ValidAccount(string text) { return text != null && AccountId.IsMatch(text); }
        public static bool ValidName(string text) { return text != null && Name.IsMatch(text); }
        public static bool ValidToken(string text) { return !string.IsNullOrEmpty(text) && text.Length >= 20 && text.Length <= 200 && text.IndexOfAny(new[] { ' ', '\t', '\r', '\n', '"' }) < 0; }

        // The newest build of Workers Builds: result[] with build_uuid, status, build_outcome, build_trigger_metadata and created_on.
        public static CloudflareBuild ParseWorkers(string json)
        {
            return Newest(json, item =>
            {
                CloudflareBuild build = new CloudflareBuild { Id = Text(item, "build_uuid") };
                string outcome = Text(item, "build_outcome").ToLowerInvariant();
                string status = Text(item, "status").ToLowerInvariant();
                build.State = Outcome(outcome, status);
                build.Finished = Time(Text(item, "stopped_on"));
                JsonElement meta;
                if (item.TryGetProperty("build_trigger_metadata", out meta) && meta.ValueKind == JsonValueKind.Object)
                {
                    build.Branch = Text(meta, "branch");
                    build.Message = Text(meta, "commit_message");
                }
                return build;
            });
        }

        // The newest deployment of a Pages project: result[] with id, latest_stage {name, status}, deployment_trigger.metadata and created_on.
        public static CloudflareBuild ParsePages(string json)
        {
            return Newest(json, item =>
            {
                CloudflareBuild build = new CloudflareBuild { Id = Text(item, "id") };
                JsonElement stage;
                string name = "", status = "";
                if (item.TryGetProperty("latest_stage", out stage) && stage.ValueKind == JsonValueKind.Object)
                {
                    name = Text(stage, "name").ToLowerInvariant();
                    status = Text(stage, "status").ToLowerInvariant();
                    build.Finished = Time(Text(stage, "ended_on"));
                }
                if (status == "failure" || status == "failed") build.State = CloudflareState.Failed;
                else if (status == "canceled" || status == "cancelled" || status == "skipped") build.State = CloudflareState.Canceled;
                else if (status == "success" && name == "deploy") build.State = CloudflareState.Success;
                else build.State = CloudflareState.Running; // idle or active, or a stage before the last one
                JsonElement trigger, meta;
                if (item.TryGetProperty("deployment_trigger", out trigger) && trigger.ValueKind == JsonValueKind.Object
                    && trigger.TryGetProperty("metadata", out meta) && meta.ValueKind == JsonValueKind.Object)
                {
                    build.Branch = Text(meta, "branch");
                    build.Message = Text(meta, "commit_message");
                }
                return build;
            });
        }

        // A Worker is asked for by name and the Builds API by its tag: the tag of the script with that name.
        public static string ParseWorkerTag(string json, string worker)
        {
            if (string.IsNullOrEmpty(json) || json.Length > 4 * 1024 * 1024) return "";
            try
            {
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement result;
                    if (!document.RootElement.TryGetProperty("result", out result) || result.ValueKind != JsonValueKind.Array) return "";
                    foreach (JsonElement item in result.EnumerateArray())
                        if (item.ValueKind == JsonValueKind.Object && string.Equals(Text(item, "id"), worker, StringComparison.OrdinalIgnoreCase))
                            return Text(item, "tag");
                }
            }
            catch (Exception)
            {
            }
            return "";
        }

        static CloudflareState Outcome(string outcome, string status)
        {
            if (outcome.Length > 0)
            {
                if (outcome == "success" || outcome == "succeeded") return CloudflareState.Success;
                if (outcome.StartsWith("cancel", StringComparison.Ordinal)) return CloudflareState.Canceled;
                return CloudflareState.Failed; // fail, failure, failed, error...
            }
            if (status.StartsWith("cancel", StringComparison.Ordinal)) return CloudflareState.Canceled;
            return CloudflareState.Running; // queued, initializing, running: no outcome yet
        }

        static CloudflareBuild Newest(string json, Func<JsonElement, CloudflareBuild> read)
        {
            if (string.IsNullOrEmpty(json) || json.Length > 4 * 1024 * 1024) return null;
            try
            {
                using (JsonDocument document = JsonDocument.Parse(json))
                {
                    JsonElement result;
                    if (!document.RootElement.TryGetProperty("result", out result) || result.ValueKind != JsonValueKind.Array) return null;
                    CloudflareBuild newest = null;
                    foreach (JsonElement item in result.EnumerateArray())
                    {
                        if (item.ValueKind != JsonValueKind.Object) continue;
                        CloudflareBuild build = read(item);
                        if (build.Id.Length == 0) continue;
                        DateTime created;
                        if (DateTime.TryParse(Text(item, "created_on"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out created)) build.Created = created;
                        if (newest == null || build.Created > newest.Created) newest = build;
                    }
                    return newest;
                }
            }
            catch (Exception)
            {
                return null; // Not what was expected
            }
        }

        static DateTime Time(string text)
        {
            DateTime time;
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out time) ? time : DateTime.MinValue;
        }

        // "45s", "2m 14s", "1h 05m": the same in every language.
        public static string Duration(TimeSpan span)
        {
            int total = span.TotalSeconds < 0 ? 0 : (int)span.TotalSeconds;
            if (total >= 3600) return string.Format(CultureInfo.InvariantCulture, "{0}h {1:00}m", total / 3600, total % 3600 / 60);
            if (total >= 60) return string.Format(CultureInfo.InvariantCulture, "{0}m {1:00}s", total / 60, total % 60);
            return total + "s";
        }

        static string Text(JsonElement item, string name)
        {
            JsonElement value;
            if (item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String) return value.GetString() ?? "";
            return "";
        }

        // The first line of a commit message, short enough for the island.
        public static string Short(string message, int max)
        {
            if (string.IsNullOrWhiteSpace(message)) return "";
            string line = message.Trim().Split('\n')[0].Trim();
            return line.Length <= max ? line : line.Substring(0, max - 1).TrimEnd() + "…";
        }
    }

    // Tells what changed between two looks at the newest build. The first look only learns where things are: opening the app in
    // the middle of a build, or after a finished one, does not announce anything old.
    sealed class CloudflareTracker
    {
        string seenId;
        CloudflareState seenState;
        bool first = true;

        public CloudflareEvent Next(CloudflareBuild build)
        {
            if (build == null) return CloudflareEvent.None;
            CloudflareEvent result = CloudflareEvent.None;
            if (!first)
            {
                if (build.Id != seenId)
                {
                    // A new build; one that is already over was quicker than the look
                    if (build.State == CloudflareState.Running) result = CloudflareEvent.Started;
                    else result = Ended(build.State);
                }
                else if (seenState == CloudflareState.Running && build.State != CloudflareState.Running) result = Ended(build.State);
            }
            first = false;
            seenId = build.Id;
            seenState = build.State;
            return result;
        }

        static CloudflareEvent Ended(CloudflareState state)
        {
            return state == CloudflareState.Success ? CloudflareEvent.Done : state == CloudflareState.Failed ? CloudflareEvent.Failed : CloudflareEvent.None;
        }
    }
}
