using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Windows.Threading;

namespace WindowsIsland
{
    // Follows OpenAI Codex without touching its login. Codex writes each session as a JSON-lines file in
    // ~/.codex/sessions/YYYY/MM/DD. From the end of the newest one the island takes only two things:
    // whether the last task started or completed, and the rate-limit percentages Codex records. Prompts,
    // replies and file contents are never kept.
    sealed class CodexService
    {
        const int PollMs = 2000;
        const int RecentDays = 10;
        static readonly TimeSpan WalkEvery = TimeSpan.FromMinutes(5); // With no recent session, how often every folder is looked at
        static readonly TimeSpan StaleTask = TimeSpan.FromMinutes(30); // A task with no writes for this long has died

        public event Action Changed;
        public event Action Finished;

        public bool Installed { get; private set; }
        public bool Working { get; private set; }
        public DateTime? WorkingSince { get; private set; }
        public UsageWindow Session { get; private set; }
        public UsageWindow Weekly { get; private set; }

        readonly Dispatcher dispatcher;
        Timer timer;
        int polling;
        string signature;
        string lastFile;    // The newest session file
        string workingFile; // The file of the task last seen running, to tell when that task completes
        readonly Dictionary<string, CodexLog> logs = new Dictionary<string, CodexLog>();
        readonly Dictionary<string, string> stamps = new Dictionary<string, string>(); // Size and time of each file when last read
        string oldNewest;
        DateTime walkedAt = DateTime.MinValue;

        sealed class Snapshot
        {
            public bool Installed;
            public bool Working;
            public DateTime? WorkingSince;
            public UsageWindow Session;
            public UsageWindow Weekly;
            public bool Completed; // The task that was running has completed
        }

        public CodexService(Dispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        static string Home
        {
            get
            {
                string configured = Environment.GetEnvironmentVariable("CODEX_HOME");
                return !string.IsNullOrEmpty(configured)
                    ? configured
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codex");
            }
        }

        // Made-up activity and limits for previews and documentation images.
        public void UseSample()
        {
            Installed = true;
            Working = true;
            WorkingSince = DateTime.Now.AddSeconds(-125);
            Session = new UsageWindow { Percent = 23, ResetsAt = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 3) };
            Weekly = new UsageWindow { Percent = 9, ResetsAt = DateTime.Now.Date.AddDays(4).AddHours(14) };
        }

        // Support aid (--diagnose-codex): reads once and describes what the island sees, numbers only.
        public string Diagnose()
        {
            Snapshot snapshot = Read();
            return "installed=" + snapshot.Installed + " file=" + (lastFile == null ? "none" : Path.GetFileName(lastFile)) +
                   " working=" + snapshot.Working + " since=" + snapshot.WorkingSince +
                   " session=" + snapshot.Session?.Percent + "% resets=" + snapshot.Session?.ResetsAt +
                   " weekly=" + snapshot.Weekly?.Percent + "% resets=" + snapshot.Weekly?.ResetsAt;
        }

        public void Start()
        {
            timer = new Timer(_ => Poll(), null, 500, PollMs);
        }

        void Poll()
        {
            if (Interlocked.Exchange(ref polling, 1) == 1) return;
            try
            {
                Snapshot snapshot = Read();
                string next = snapshot.Installed + "|" + snapshot.Working + "|" + snapshot.WorkingSince + "|" + snapshot.Session?.Percent + "|" +
                              snapshot.Session?.ResetsAt + "|" + snapshot.Weekly?.Percent + "|" + snapshot.Weekly?.ResetsAt;
                if (next == signature && !snapshot.Completed) return;
                signature = next;
                dispatcher.BeginInvoke(new Action(() => Apply(snapshot)));
            }
            catch (Exception)
            {
                // Tried again on the next tick.
            }
            finally
            {
                Interlocked.Exchange(ref polling, 0);
            }
        }

        void Apply(Snapshot snapshot)
        {
            Installed = snapshot.Installed;
            Working = snapshot.Working;
            WorkingSince = snapshot.WorkingSince;
            if (snapshot.Session != null) Session = snapshot.Session;
            if (snapshot.Weekly != null) Weekly = snapshot.Weekly;

            // Only a task that completed: not one that was cancelled, went stale, or gave way to another session file
            if (snapshot.Completed) Finished?.Invoke();
            Changed?.Invoke();
        }

        Snapshot Read()
        {
            Snapshot snapshot = new Snapshot { Installed = Directory.Exists(Home) };
            if (!snapshot.Installed) return snapshot;

            FileInfo newest = NewestSession();
            if (newest == null) return snapshot;
            lastFile = newest.FullName;

            CodexLog log = Refresh(newest);
            snapshot.Working = log.Lifecycle == "task_started" && !Stale(newest);
            snapshot.WorkingSince = snapshot.Working ? log.StartedAt : null;
            if (log.Limits != null) ParseLimits(log.Limits, snapshot);

            if (workingFile != null)
            {
                FileInfo was = new FileInfo(workingFile);
                CodexLog before = !was.Exists ? null : was.FullName == newest.FullName ? log : Refresh(was);
                if (before == null || before.Lifecycle != "task_started")
                {
                    snapshot.Completed = !snapshot.Working && before?.Lifecycle == "task_complete";
                    workingFile = null;
                }
                else if (Stale(was)) workingFile = null;
            }
            if (snapshot.Working) workingFile = newest.FullName;
            return snapshot;
        }

        // A task with no writes for a long time has died.
        static bool Stale(FileInfo file)
        {
            return DateTime.UtcNow - file.LastWriteTimeUtc >= StaleTask;
        }

        // What the file says now; only what is new is read, and nothing when it did not change.
        CodexLog Refresh(FileInfo file)
        {
            CodexLog log;
            if (!logs.TryGetValue(file.FullName, out log))
            {
                if (logs.Count >= 16) { logs.Clear(); stamps.Clear(); }
                logs[file.FullName] = log = new CodexLog();
            }
            string stamp = file.Length + "|" + file.LastWriteTimeUtc.Ticks, seen;
            if (stamps.TryGetValue(file.FullName, out seen) && seen == stamp) return log;
            using (FileStream stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                log.Read(stream);
            stamps[file.FullName] = stamp;
            return log;
        }

        // The session files of the last few days, newest first by write time.
        FileInfo NewestSession()
        {
            string root = Path.Combine(Home, "sessions");
            if (!Directory.Exists(root)) return null;

            FileInfo newest = null;
            DateTime today = DateTime.Now.Date;
            for (int day = 0; day < RecentDays; day++)
            {
                DateTime date = today.AddDays(-day);
                string folder = Path.Combine(root, date.ToString("yyyy", CultureInfo.InvariantCulture),
                    date.ToString("MM", CultureInfo.InvariantCulture), date.ToString("dd", CultureInfo.InvariantCulture));
                if (!Directory.Exists(folder)) continue;
                foreach (FileInfo file in new DirectoryInfo(folder).EnumerateFiles("*.jsonl"))
                    if (newest == null || file.LastWriteTimeUtc > newest.LastWriteTimeUtc) newest = file;
            }
            if (newest != null) return newest;

            // Nothing recent: fall back to the newest file anywhere, for the last known limits. Walking every folder is
            // not repeated on each tick: a new session shows up in today's folder, looked at above.
            if (DateTime.UtcNow - walkedAt < WalkEvery)
                return oldNewest != null && File.Exists(oldNewest) ? new FileInfo(oldNewest) : null;
            walkedAt = DateTime.UtcNow;
            foreach (FileInfo file in new DirectoryInfo(root).EnumerateFiles("*.jsonl", SearchOption.AllDirectories))
                if (newest == null || file.LastWriteTimeUtc > newest.LastWriteTimeUtc) newest = file;
            oldNewest = newest?.FullName;
            return newest;
        }

        // Only the numbers: used percentage and reset time of the 5-hour (primary) and weekly (secondary) windows.
        static void ParseLimits(string line, Snapshot snapshot)
        {
            try
            {
                using (JsonDocument document = JsonDocument.Parse(line))
                {
                    JsonElement payload, info, limits;
                    if (!document.RootElement.TryGetProperty("payload", out payload)) return;
                    if (!payload.TryGetProperty("rate_limits", out limits) &&
                        !(payload.TryGetProperty("info", out info) && info.ValueKind == JsonValueKind.Object && info.TryGetProperty("rate_limits", out limits)))
                        return;
                    if (limits.ValueKind != JsonValueKind.Object) return;

                    UsageWindow primary = Window(limits, "primary");
                    UsageWindow secondary = Window(limits, "secondary");
                    if (primary != null) snapshot.Session = primary;
                    if (secondary != null) snapshot.Weekly = secondary;
                }
            }
            catch (Exception)
            {
            }
        }

        static UsageWindow Window(JsonElement limits, string name)
        {
            JsonElement window, used, resets;
            if (!limits.TryGetProperty(name, out window) || window.ValueKind != JsonValueKind.Object) return null;
            UsageWindow result = new UsageWindow();
            if (window.TryGetProperty("used_percent", out used) && used.ValueKind == JsonValueKind.Number)
                result.Percent = (int)Math.Round(used.GetDouble());
            long seconds;
            if (window.TryGetProperty("resets_at", out resets) && resets.ValueKind == JsonValueKind.Number && resets.TryGetInt64(out seconds))
                result.ResetsAt = DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime;
            return result.Percent.HasValue ? result : null;
        }
    }
}
