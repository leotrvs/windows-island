using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using System.Diagnostics.Eventing.Reader;
using Microsoft.Win32;

namespace WindowsIsland
{
    // An activity the island notices by itself, to be shown like one a script posted.
    sealed class WatchedActivity
    {
        public string Id = "", App = "", Title = "", Text = "", Glyph = "";
        public int Progress = -1;
        public bool Done, Gone, Error;
    }

    static class ActivityWatch
    {
        public static bool Running(string processName)
        {
            Process[] found = Process.GetProcessesByName(processName);
            foreach (Process process in found) process.Dispose();
            return found.Length > 0;
        }
    }

    // OBS recording or streaming, from the lines OBS writes in its own log (read only; OBS is not touched).
    sealed class ObsService
    {
        public event Action<WatchedActivity> Updated;

        readonly DispatcherTimer timer;
        readonly Poller poller = new Poller();
        bool recording, streaming;

        public ObsService(Dispatcher dispatcher)
        {
            timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) => Poll();
        }

        public void Start()
        {
            if (timer.IsEnabled) return;
            Poll();
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            poller.Cancel();
            Report("obs-rec", false, TimeSpan.Zero, ref recording);
            Report("obs-live", false, TimeSpan.Zero, ref streaming);
        }

        static string LatestLog()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "obs-studio", "logs");
            if (!Directory.Exists(folder)) return null;
            return new DirectoryInfo(folder).GetFiles("*.txt").OrderByDescending(f => f.LastWriteTimeUtc).Select(f => f.FullName).FirstOrDefault();
        }

        void Poll()
        {
            poller.Run(Read, found =>
            {
                TimeSpan now = DateTime.Now.TimeOfDay;
                Report("obs-rec", found.rec.HasValue, found.rec.HasValue ? ObsLog.Since(found.rec.Value, now) : TimeSpan.Zero, ref recording);
                Report("obs-live", found.live.HasValue, found.live.HasValue ? ObsLog.Since(found.live.Value, now) : TimeSpan.Zero, ref streaming);
            });
        }

        // When the recording and the stream started, from the log, or nothing. Runs off the window's thread.
        static (TimeSpan? rec, TimeSpan? live) Read()
        {
            TimeSpan? rec = null, live = null;
            if (ActivityWatch.Running("obs64"))
            {
                string path = LatestLog();
                if (path != null)
                {
                    using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    {
                        const int Tail = 256 * 1024;
                        if (stream.Length > Tail) stream.Seek(-Tail, SeekOrigin.End);
                        using (StreamReader reader = new StreamReader(stream)) ObsLog.Read(reader.ReadToEnd(), out rec, out live);
                    }
                }
            }
            return (rec, live);
        }

        void Report(string id, bool on, TimeSpan elapsed, ref bool was)
        {
            if (!on)
            {
                if (was) Updated?.Invoke(new WatchedActivity { Id = id, Gone = true });
                was = false;
                return;
            }
            was = true;
            Updated?.Invoke(new WatchedActivity
            {
                Id = id,
                App = "OBS",
                Title = id == "obs-rec" ? Strings.ObsRecording : Strings.ObsStreaming,
                Text = ObsLog.Clock(elapsed),
                Glyph = "",
            });
        }
    }

    // The Windows Game Bar's screen recording (Win+Alt+R): it writes a video in Videos\Captures while it records, a file that grows
    // every second and that no other program can open until it stops. Only that folder is looked at, only for the newest video.
    sealed class GameBarService
    {
        public event Action<WatchedActivity> Updated;

        readonly DispatcherTimer timer;
        readonly Poller poller = new Poller();
        bool recording;
        DateTime seenSince = DateTime.MinValue;

        public GameBarService(Dispatcher dispatcher)
        {
            timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) => Poll();
        }

        public void Start()
        {
            if (timer.IsEnabled) return;
            Poll();
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            poller.Cancel();
            if (recording) Updated?.Invoke(new WatchedActivity { Id = "gamebar-rec", Gone = true });
            recording = false;
        }

        void Poll()
        {
            poller.Run(Recording, Show);
        }

        // The video being written right now, or null. Runs off the window's thread.
        static string Recording()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Captures");
            FileInfo newest = Directory.Exists(folder)
                ? new DirectoryInfo(folder).GetFiles("*.mp4").OrderByDescending(f => f.LastWriteTimeUtc).FirstOrDefault()
                : null;
            bool on = false;
            if (newest != null && DateTime.UtcNow - newest.LastWriteTimeUtc < TimeSpan.FromSeconds(6))
            {
                try
                {
                    using (new FileStream(newest.FullName, FileMode.Open, FileAccess.Read, FileShare.None)) { }
                }
                catch (IOException)
                {
                    on = true; // Still being written
                }
            }
            return on ? newest.Name : null;
        }

        void Show(string video)
        {
            if (video == null)
            {
                if (recording) Updated?.Invoke(new WatchedActivity { Id = "gamebar-rec", Gone = true });
                recording = false;
                seenSince = DateTime.MinValue;
                return;
            }
            DateTime start = ObsLog.StartFromName(video) ?? (seenSince == DateTime.MinValue ? (seenSince = DateTime.Now) : seenSince);
            TimeSpan elapsed = DateTime.Now - start;
            if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
            recording = true;
            Updated?.Invoke(new WatchedActivity { Id = "gamebar-rec", App = "Xbox Game Bar", Title = Strings.ObsRecording, Text = ObsLog.Clock(elapsed), Glyph = "\uE7C8" });
        }
    }

    // Windows Update: that it is installing (the servicing process is busy for a while) and that a restart is needed.
    // Both only as notices: the island cannot read a percentage that Windows keeps to itself.
    sealed class WindowsUpdateService
    {
        public event Action<WatchedActivity> Updated;

        readonly DispatcherTimer timer;
        readonly Poller poller = new Poller();
        bool installing, rebootShown;
        DateTime rebootAt = DateTime.MinValue;

        public WindowsUpdateService(Dispatcher dispatcher)
        {
            timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(10) };
            timer.Tick += (s, e) => Poll();
        }

        public void Start()
        {
            if (timer.IsEnabled) return;
            Poll();
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            poller.Cancel();
            if (installing) Updated?.Invoke(new WatchedActivity { Id = "wu-install", Gone = true });
            installing = false;
        }

        // The Windows Update client's own log: an update started installing (43) and nothing finished it (19 success, 20 failure) in
        // the last hour and a half. TiWorker alone proves nothing: Windows runs it for maintenance and when the Update page looks
        // for updates, with nothing being installed.
        static bool InstallStarted()
        {
            try
            {
                string query = "*[System[(EventID=43 or EventID=19 or EventID=20) and TimeCreated[timediff(@SystemTime) <= 5400000]]]";
                EventLogQuery request = new EventLogQuery("Microsoft-Windows-WindowsUpdateClient/Operational", PathType.LogName, query) { ReverseDirection = true };
                using (EventLogReader reader = new EventLogReader(request))
                using (EventRecord last = reader.ReadEvent())
                    return last != null && last.Id == 43;
            }
            catch (Exception)
            {
                return false; // The log cannot be read: nothing is claimed
            }
        }

        static bool RebootNeeded()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired")) return key != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        void Poll()
        {
            poller.Run(Read, found => Show(found.busy, found.installing, found.reboot));
        }

        // Runs off the window's thread.
        static (bool busy, bool installing, bool reboot) Read()
        {
            bool busy = ActivityWatch.Running("TiWorker");
            return (busy, busy && InstallStarted(), !busy && RebootNeeded());
        }

        void Show(bool busy, bool now, bool reboot)
        {
            // Installing: the update client said an install started and has not said it finished, and Windows' servicing
            // process is working on it
            if (now)
                Updated?.Invoke(new WatchedActivity { Id = "wu-install", App = "Windows", Title = Strings.WuInstalling, Glyph = "" });
            else if (installing)
                Updated?.Invoke(new WatchedActivity { Id = "wu-install", Gone = true });
            installing = now;

            // The restart notice shows once per run of the island, for a minute and a half
            if (!rebootShown && !busy && reboot)
            {
                rebootShown = true;
                rebootAt = DateTime.Now;
            }
            if (rebootShown && DateTime.Now - rebootAt < TimeSpan.FromSeconds(90))
                Updated?.Invoke(new WatchedActivity { Id = "wu-reboot", App = "Windows", Title = Strings.WuReboot, Glyph = "" });
            else if (rebootShown && rebootAt != DateTime.MinValue)
            {
                Updated?.Invoke(new WatchedActivity { Id = "wu-reboot", Gone = true });
                rebootAt = DateTime.MinValue;
            }
        }
    }
}
