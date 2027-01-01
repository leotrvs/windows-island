using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Threading;

namespace WindowsIsland
{
    // Follows Claude Code without ever touching its login: the status of running sessions comes from the
    // small files Claude Code keeps per session, and the limits from Claude Code's own /usage command.
    // When Claude Usage Taskbar is installed and has fresher numbers, its file is used instead.
    sealed class ClaudeService
    {
        sealed class SessionInfo
        {
            public string Id;
            public string Name;
            public string Status;
            public string Question;
            public DateTime StatusSince;
            public int Pid;
            public bool Desktop;
        }


        sealed class Seen
        {
            public string Status;
            public DateTime Since;
        }

        static readonly TimeSpan MinimumWorkForAlert = TimeSpan.FromSeconds(5);

        public event Action Changed;
        // weekly?, level (75, 90, 100, or 0 when the limit renewed), percent now, when it renews
        public event Action<bool, int, int, DateTime?> LimitAlert;
        public event Action<bool, string> Alert; // true when Claude is waiting for the user, false when it finished

        public int Running { get; private set; }
        public int Busy { get; private set; }
        public int Waiting { get; private set; }
        public DateTime? BusySince { get; private set; }
        public string BusyName { get; private set; }

        // Every session that is working or waiting, waiting ones first, then the longest running.
        public sealed class ActiveSession
        {
            public string Name;
            public bool Waiting;
            public DateTime Since;
            public string Question; // What a waiting chat asks, when it asked a question
            public int Pid;         // The process of the session, to bring its window to the front
            public bool Desktop;    // A chat of the Claude desktop app (otherwise Claude Code in a terminal)
        }

        // When, at the current pace, each limit would run out before it renews (null when it would not or there is too little data)
        public DateTime? SessionLimitAt { get; private set; }
        public DateTime? WeeklyLimitAt { get; private set; }
        // At this pace the limit runs out: weekly?, when, when it renews
        public event Action<bool, DateTime, DateTime?> Forecast;
        public DayStats Day { get; private set; } = new DayStats(Path.Combine(Settings.Folder, "day.json"));
        public string LastQuestion { get; private set; } // The question of the chat that just started waiting
        public List<ActiveSession> Active { get; private set; } = new List<ActiveSession>();
        public string WaitingName { get; private set; }
        public UsageWindow Session { get; private set; }
        public UsageWindow Weekly { get; private set; }

        readonly Dispatcher dispatcher;
        readonly Dictionary<string, Seen> seen = new Dictionary<string, Seen>();
        Timer timer;
        int polling;
        bool primed;
        string signature;
        DateTime usageWrite = DateTime.MinValue;
        int usageVersion;
        long usageTakenTicks;  // When the numbers on screen were read (UTC)
        long lastProbeTicks;
        int probing;

        static readonly TimeSpan ProbeInterval = TimeSpan.FromMinutes(2);
        static readonly TimeSpan ProbeIdleInterval = TimeSpan.FromMinutes(10);
        static readonly TimeSpan ProbeWhenLooking = TimeSpan.FromSeconds(45);
        static readonly TimeSpan ProbeFloor = TimeSpan.FromSeconds(20);

        public bool ClaudeFound
        {
            get { return UsageProbe.ClaudeFound; }
        }

        readonly Settings settings;

        public ClaudeService(Dispatcher dispatcher, Settings settings = null)
        {
            this.dispatcher = dispatcher;
            this.settings = settings;
            // The weekly forecast was already announced for this window before the app restarted
            if (settings != null && settings.WeeklyForecastWindow.HasValue)
            {
                weeklyLimitAt.Resets = settings.WeeklyForecastWindow;
                weeklyLimitAt.Announced = settings.WeeklyForecastWindow;
            }
        }

        static string ConfigDirectory
        {
            get
            {
                string configured = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR");
                return !string.IsNullOrEmpty(configured)
                    ? configured
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");
            }
        }

        static string UsagePath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "ClaudeUsageTaskbar", "usage.json");
            }
        }

        // Made-up sessions and limits for previews and documentation images.
        public void UseSample()
        {
            Running = 2;
            Busy = 1;
            BusySince = DateTime.Now.AddSeconds(-84);
            BusyName = Strings.SampleSession;
            Session = new UsageWindow { Percent = 42, ResetsAt = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 2).AddMinutes(30) };
            Weekly = new UsageWindow { Percent = 18, ResetsAt = DateTime.Now.Date.AddDays(3).AddHours(9) };
            SessionLimitAt = DateTime.Now.AddMinutes(95);
            Day.UseSample();
        }

        // Several made-up chats, for the README images: how many are working and how many wait for you.
        public void UseSampleChats(int waiting)
        {
            DateTime now = DateTime.Now;
            Active = new List<ActiveSession>();
            if (waiting > 0) Active.Add(new ActiveSession { Name = Strings.SampleSessionTwo, Waiting = true, Since = now.AddSeconds(-20), Question = Strings.SampleQuestion });
            Active.Add(new ActiveSession { Name = Strings.SampleSession, Since = now.AddSeconds(-84) });
            Running = 2;
            Busy = waiting > 0 ? 1 : 2;
            Waiting = waiting;
            BusySince = now.AddSeconds(-84);
            BusyName = Strings.SampleSession;
            WaitingName = waiting > 0 ? Strings.SampleSessionTwo : null;
            if (waiting == 0) Active.Add(new ActiveSession { Name = Strings.SampleSessionTwo, Since = now.AddSeconds(-31) });
            SessionLimitAt = now.AddMinutes(95);
            Day.UseSample();
            Active.Sort((a, b) => a.Waiting != b.Waiting ? (a.Waiting ? -1 : 1) : a.Since.CompareTo(b.Since));
        }

        public void Start()
        {
            timer = new Timer(_ => Poll(), null, 300, 1000);
        }

        void Poll()
        {
            if (Interlocked.Exchange(ref polling, 1) == 1) return;
            try
            {
                List<SessionInfo> sessions = ReadSessions();
                UsageSnapshot usage = ReadUsage();
                dispatcher.BeginInvoke(new Action(() => Apply(sessions, usage)));
                HashSet<string> ids = new HashSet<string>();
                foreach (SessionInfo session in sessions) ids.Add(session.Id);
                ClaudeWaiting.Keep(ids);
                TimeSpan every = sessions.Count > 0 ? ProbeInterval : ProbeIdleInterval; // With nothing open, the limits barely move
                MaybeProbe(every, every);
            }
            catch (Exception ex)
            {
                // Tried again on the next tick; the failure is written to the log at most once an hour.
                Diagnostics.LogThrottled("Reading Claude sessions", ex);
            }
            finally
            {
                Interlocked.Exchange(ref polling, 0);
            }
        }

        void Apply(List<SessionInfo> sessions, UsageSnapshot usage)
        {
            int busy = 0, waiting = 0;
            List<ActiveSession> active = new List<ActiveSession>();
            DateTime? busySince = null;
            string busyName = null, waitingName = null;
            HashSet<string> present = new HashSet<string>();

            foreach (SessionInfo session in sessions)
            {
                present.Add(session.Id);
                if (session.Status == "busy" || session.Status == "waiting")
                    active.Add(new ActiveSession { Name = session.Name, Waiting = session.Status == "waiting", Since = session.StatusSince, Question = session.Question, Pid = session.Pid, Desktop = session.Desktop });
                if (session.Status == "busy")
                {
                    busy++;
                    if (busySince == null || session.StatusSince < busySince)
                    {
                        busySince = session.StatusSince;
                        busyName = session.Name;
                    }
                }
                else if (session.Status == "waiting")
                {
                    waiting++;
                    if (waitingName == null) waitingName = session.Name;
                }

                Seen previous;
                if (seen.TryGetValue(session.Id, out previous) && previous.Status != session.Status && primed)
                {
                    if (session.Status == "waiting")
                    {
                        LastQuestion = session.Question;
                        Alert?.Invoke(true, session.Name);
                    }
                    else if (previous.Status == "busy" && session.Status == "idle" &&
                             session.StatusSince - previous.Since >= MinimumWorkForAlert)
                        Alert?.Invoke(false, session.Name);
                }
                if (previous == null || previous.Status != session.Status)
                    seen[session.Id] = new Seen { Status = session.Status, Since = session.StatusSince };
            }

            foreach (string id in new List<string>(seen.Keys))
                if (!present.Contains(id)) seen.Remove(id);
            primed = true;

            List<string> busyIds = new List<string>();
            foreach (SessionInfo session in sessions) if (session.Status == "busy") busyIds.Add(session.Id);
            Day.Tick(DateTime.Now, busyIds);

            active.Sort((a, b) => a.Waiting != b.Waiting ? (a.Waiting ? -1 : 1) : a.Since.CompareTo(b.Since));
            Active = active;
            Running = sessions.Count;
            Busy = busy;
            Waiting = waiting;
            BusySince = busySince;
            BusyName = busyName;
            WaitingName = waitingName;
            if (usage != null) TakeUsage(usage);
            CheckLimit(0, Session);
            CheckLimit(1, Weekly);

            string next = Running + "|" + busy + "|" + waiting + "|" + busySince + "|" + busyName + "|" + waitingName + "|" + usageVersion;
            foreach (ActiveSession a in active) next += "|" + a.Name + a.Since.Ticks + a.Waiting;
            if (next == signature) return;
            signature = next;
            Changed?.Invoke();
        }

        // The level each limit has reached (0, 75, 90 or 100) as last seen; -1 before the first reading, which is
        // only a starting point, so opening the island at 92% does not announce it.
        readonly int[] limitLevel = { -1, -1 };
        readonly int[] limitPercent = { -1, -1 };

        void CheckLimit(int index, UsageWindow window)
        {
            if (window == null || !window.Percent.HasValue) return;
            int percent = window.EffectivePercent;
            int level = LimitMath.Level(percent);
            int before = limitLevel[index];
            limitLevel[index] = level;
            int beforePercent = limitPercent[index];
            limitPercent[index] = percent;
            int announce = LimitMath.Announce(before, level, beforePercent, percent);
            if (announce >= 0) LimitAlert?.Invoke(index == 1, announce, percent, window.EffectiveReset);
        }

        // The readings of each limit in its current window, and what was already announced for that window.
        sealed class ForecastState
        {
            public readonly List<LimitMath.Sample> Samples = new List<LimitMath.Sample>();
            public DateTime? Resets;       // The window these readings belong to
            public DateTime? Announced;    // The limit time announced for this window
            public DateTime? Predicted;    // The latest forecast
        }

        ForecastState sessionLimitAt = new ForecastState();
        ForecastState weeklyLimitAt = new ForecastState();

        void CheckForecast(int index, UsageWindow window, double hours, ref ForecastState state, TimeSpan threshold)
        {
            state.Predicted = null;
            if (window == null || !window.Percent.HasValue || !window.EffectiveReset.HasValue) return;
            DateTime now = DateTime.Now;
            DateTime resets = window.EffectiveReset.Value;
            // The reset time wobbles by seconds between readings; a different window is a clearly different reset time
            if (!state.Resets.HasValue || (resets - state.Resets.Value).Duration() > TimeSpan.FromMinutes(10))
            {
                state.Samples.Clear();
                state.Announced = null;
            }
            state.Resets = resets;
            state.Samples.Add(new LimitMath.Sample { Time = now, Percent = window.Percent.Value });
            DateTime start = resets.AddHours(-hours);
            state.Samples.RemoveAll(s => s.Time < start);

            DateTime? when = LimitMath.Forecast(window.Percent.Value, resets, hours, state.Samples, now);
            state.Predicted = when;
            if (!when.HasValue) return;
            if (!LimitMath.ShouldAnnounceForecast(state.Announced, when.Value, threshold)) return;
            state.Announced = when;
            if (index == 1 && settings != null)
            {
                settings.WeeklyForecastWindow = resets; // Remembered across restarts: once per week
                settings.Save();
            }
            Forecast?.Invoke(index == 1, when.Value, resets);
        }

        // Called when the user opens the Claude panel, so the limits are fresh when someone looks.
        public void RefreshUsage()
        {
            MaybeProbe(ProbeWhenLooking, ProbeFloor);
        }

        void MaybeProbe(TimeSpan maxAge, TimeSpan minGap)
        {
            long now = DateTime.UtcNow.Ticks;
            if (now - Interlocked.Read(ref usageTakenTicks) < maxAge.Ticks) return;
            if (now - Interlocked.Read(ref lastProbeTicks) < minGap.Ticks) return;
            if (Interlocked.Exchange(ref probing, 1) == 1) return;

            Interlocked.Exchange(ref lastProbeTicks, now);
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    UsageSnapshot snapshot = UsageProbe.Run();
                    dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (snapshot != null) TakeUsage(snapshot);
                        else Changed?.Invoke(); // Lets the panel explain when Claude Code is missing
                    }));
                }
                finally
                {
                    Interlocked.Exchange(ref probing, 0);
                }
            });
        }

        // Keeps whichever reading is newest: our own /usage run or Claude Usage Taskbar's file.
        void TakeUsage(UsageSnapshot usage)
        {
            if (usage.TakenUtc.Ticks <= Interlocked.Read(ref usageTakenTicks)) return;
            Interlocked.Exchange(ref usageTakenTicks, usage.TakenUtc.Ticks);
            Session = usage.Session;
            Weekly = usage.Weekly;
            CheckForecast(0, Session, 5, ref sessionLimitAt, TimeSpan.FromMinutes(60));
            CheckForecast(1, Weekly, 7 * 24, ref weeklyLimitAt, LimitMath.OncePerWindow); // The weekly pace swings a lot: warned once per week, not whenever it moves
            SessionLimitAt = sessionLimitAt.Predicted;
            WeeklyLimitAt = weeklyLimitAt.Predicted;
            usageVersion++;
            signature = null;
            Changed?.Invoke();
        }

        static readonly string TempFolder = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        // Reading the limits starts a short-lived Claude Code in the temp folder; it must not look like a chat.
        static bool IsProbeFolder(string cwd)
        {
            if (string.IsNullOrEmpty(cwd)) return false;
            try
            {
                string full = Path.GetFullPath(cwd).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return full.Equals(TempFolder, StringComparison.OrdinalIgnoreCase) ||
                       full.StartsWith(TempFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        static List<SessionInfo> ReadSessions()
        {
            List<SessionInfo> sessions = new List<SessionInfo>();
            string folder = Path.Combine(ConfigDirectory, "sessions");
            if (!Directory.Exists(folder)) return sessions;

            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try
                {
                    using (JsonDocument document = JsonDocument.Parse(ReadShared(file)))
                    {
                        JsonElement root = document.RootElement;
                        if (Text(root, "kind") != "interactive") continue; // Background reads are not sessions.
                        if (IsProbeFolder(Text(root, "cwd"))) continue; // The /usage reads (ours and other tools') run in the temp folder.

                        JsonElement pid;
                        int processId;
                        if (!root.TryGetProperty("pid", out pid) || !pid.TryGetInt32(out processId))
                            continue;
                        JsonElement since;
                        long milliseconds;
                        DateTime? statusSince = root.TryGetProperty("statusUpdatedAt", out since) && since.TryGetInt64(out milliseconds)
                            ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).LocalDateTime
                            : (DateTime?)null;
                        if (!IsRunning(processId, statusSince)) continue; // The files outlive their process.

                        SessionInfo session = new SessionInfo();
                        session.Id = Text(root, "sessionId") ?? file;
                        session.Pid = processId;
                        session.Desktop = (Text(root, "entrypoint") ?? "").IndexOf("desktop", StringComparison.OrdinalIgnoreCase) >= 0;
                        session.Status = Text(root, "status") ?? "idle";
                        session.Name = Text(root, "name");
                        if (string.IsNullOrWhiteSpace(session.Name)) session.Name = "Claude Code";
                        session.StatusSince = statusSince ?? DateTime.Now;
                        // Claude Desktop keeps a session "busy" while it asks for a permission, so look at the transcript too
                        if (session.Status == "busy" && ClaudeWaiting.IsWaiting(session.Id, processId)) session.Status = "waiting";
                        // A chat that ended its turn with a question for you (the yellow dot in Claude Desktop) also waits
                        else if (session.Status == "idle" || session.Status == "busy")
                        {
                            string question;
                            System.Collections.Generic.List<string> buttons;
                            if (ClaudeWaiting.IsAsking(session.Id, out question, out buttons))
                            {
                                session.Status = "waiting";
                                session.Question = question;
                            }
                        }
                        sessions.Add(session);
                    }
                }
                catch (Exception)
                {
                    // Files are rewritten while sessions run, so an unreadable one is skipped this time.
                }
            }
            return sessions;
        }

        UsageSnapshot ReadUsage()
        {
            try
            {
                string path = UsagePath;
                if (!File.Exists(path)) return null;
                DateTime write = File.GetLastWriteTimeUtc(path);
                if (write == usageWrite) return null;

                using (JsonDocument document = JsonDocument.Parse(ReadShared(path)))
                {
                    UsageSnapshot pair = new UsageSnapshot();
                    pair.Session = Window(document.RootElement, "five_hour");
                    pair.Weekly = Window(document.RootElement, "seven_day");
                    pair.TakenUtc = write;
                    usageWrite = write;
                    return pair;
                }
            }
            catch (Exception)
            {
                return null; // A partial write is read again on the next tick.
            }
        }

        static UsageWindow Window(JsonElement root, string name)
        {
            UsageWindow window = new UsageWindow();
            JsonElement data;
            if (!root.TryGetProperty(name, out data) || data.ValueKind != JsonValueKind.Object) return window;

            JsonElement percent;
            if (data.TryGetProperty("used_percentage", out percent) && percent.ValueKind == JsonValueKind.Number)
                window.Percent = (int)Math.Round(percent.GetDouble());

            JsonElement resets;
            if (data.TryGetProperty("resets_at", out resets))
            {
                long seconds;
                DateTimeOffset parsed;
                if (resets.ValueKind == JsonValueKind.Number && resets.TryGetInt64(out seconds))
                    window.ResetsAt = DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime;
                else if (resets.ValueKind == JsonValueKind.String &&
                         DateTimeOffset.TryParse(resets.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    window.ResetsAt = parsed.LocalDateTime;
            }
            return window;
        }

        static string ReadShared(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                return reader.ReadToEnd();
        }

        static string Text(JsonElement root, string name)
        {
            JsonElement value;
            return root.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }

        // Windows reuses process numbers: one that started after the session last wrote its status is another program.
        static bool IsRunning(int processId, DateTime? statusSince)
        {
            try
            {
                using (Process process = Process.GetProcessById(processId))
                {
                    if (!statusSince.HasValue) return true;
                    try { return process.StartTime <= statusSince.Value.AddMinutes(1); }
                    catch (Exception) { return true; } // Not allowed to ask: taken as the same process
                }
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
