using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using System.Diagnostics;
using System.Windows.Interop;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace WindowsIsland
{
    // A countdown timer or a stopwatch, started from the tray menu. One instance feeds every island.
    sealed class TimerService
    {
        public enum Kind { None, Countdown, Stopwatch }

        // The lengths offered by the - and + buttons in the island, in minutes.
        public static readonly int[] Steps = { 1, 2, 3, 5, 10, 15, 20, 25, 30, 45, 60, 90, 120 };

        // Pomodoro: focus, a short break, focus again... and a long break after every few focuses
        public enum Phase { Focus, Break, LongBreak }
        public bool Pomodoro { get; private set; }
        public Phase Current { get; private set; } = Phase.Focus;
        public int Cycle { get; private set; } = 1;
        public int CyclesBeforeLong = 4;
        public int FocusMinutes = 25, BreakMinutes = 5, LongBreakMinutes = 15;
        public event Action<Phase> PhaseChanged;

        public Kind Mode { get; private set; }
        public bool Paused { get; private set; }
        public int ChosenMinutes { get; set; } = 5; // What Start uses
        public event Action Changed;
        public event Action Finished;

        DateTime started;
        TimeSpan before; // Time counted before the last pause
        TimeSpan length;
        readonly DispatcherTimer tick;

        public TimerService(Dispatcher dispatcher)
        {
            tick = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromMilliseconds(250) };
            tick.Tick += (s, e) =>
            {
                if (Mode == Kind.Countdown && !Paused && length - Elapsed <= TimeSpan.Zero)
                {
                    if (Pomodoro) { NextPhase(); return; }
                    Stop();
                    Finished?.Invoke();
                }
            };
        }

        public bool Running { get { return Mode != Kind.None; } }

        // How much of a countdown is left, 0-1 (0 for a stopwatch)
        public double Fraction
        {
            get { return Mode == Kind.Countdown && length > TimeSpan.Zero ? Math.Clamp(Shown.TotalSeconds / length.TotalSeconds, 0, 1) : 0; }
        }

        TimeSpan Elapsed { get { return before + (Paused ? TimeSpan.Zero : SampleClock.UtcNow - started); } }

        // Time left on a countdown, or time elapsed on a stopwatch.
        public TimeSpan Shown
        {
            get
            {
                if (Mode == Kind.Countdown) { TimeSpan left = length - Elapsed; return left < TimeSpan.Zero ? TimeSpan.Zero : left; }
                if (Mode == Kind.Stopwatch) return Elapsed;
                return TimeSpan.Zero;
            }
        }

        public void StartCountdown(int minutes)
        {
            Pomodoro = false;
            Mode = Kind.Countdown;
            length = TimeSpan.FromMinutes(Math.Clamp(minutes, 1, 600));
            Begin();
        }

        public void StartStopwatch()
        {
            Pomodoro = false;
            Mode = Kind.Stopwatch;
            Begin();
        }

        public void StartPomodoro()
        {
            Pomodoro = true;
            Cycle = 1;
            Current = Phase.Focus;
            Mode = Kind.Countdown;
            length = TimeSpan.FromMinutes(Math.Clamp(FocusMinutes, 1, 600));
            Begin();
        }

        // To the next phase, now (when the time ran out, or when it is skipped)
        public void Skip()
        {
            if (Pomodoro && Mode != Kind.None) NextPhase();
        }

        void NextPhase()
        {
            if (Current == Phase.Focus) Current = Cycle % Math.Max(1, CyclesBeforeLong) == 0 ? Phase.LongBreak : Phase.Break;
            else
            {
                Cycle = Current == Phase.LongBreak ? 1 : Cycle + 1;
                Current = Phase.Focus;
            }
            int minutes = Current == Phase.Focus ? FocusMinutes : Current == Phase.Break ? BreakMinutes : LongBreakMinutes;
            Mode = Kind.Countdown;
            length = TimeSpan.FromMinutes(Math.Clamp(minutes, 1, 600));
            Begin();
            PhaseChanged?.Invoke(Current);
        }

        void Begin()
        {
            before = TimeSpan.Zero;
            Paused = false;
            started = SampleClock.UtcNow;
            tick.Start();
            Changed?.Invoke();
        }

        public void PauseOrResume()
        {
            if (Mode == Kind.None) return;
            if (Paused) { started = SampleClock.UtcNow; Paused = false; }
            else { before = Elapsed; Paused = true; }
            Changed?.Invoke();
        }

        public void Stop()
        {
            if (Mode == Kind.None) return;
            Mode = Kind.None;
            Pomodoro = false;
            Paused = false;
            tick.Stop();
            Changed?.Invoke();
        }

        // Moves the chosen length to the next or previous step.
        public void Nudge(int direction)
        {
            int index = Array.FindIndex(Steps, m => m >= ChosenMinutes);
            if (index < 0) index = Steps.Length - 1;
            if (Steps[index] != ChosenMinutes && direction < 0) direction = 0; // Between steps: snap down
            ChosenMinutes = Steps[Math.Clamp(index + direction, 0, Steps.Length - 1)];
            Changed?.Invoke();
        }

        public static string Format(TimeSpan t)
        {
            int total = (int)Math.Ceiling(t.TotalSeconds);
            if (total < 0) total = 0;
            int h = total / 3600, m = total / 60 % 60, s = total % 60;
            return h > 0 ? string.Format("{0}:{1:00}:{2:00}", h, m, s) : string.Format("{0}:{1:00}", m, s);
        }
    }

    // Whether the microphone or camera is in use right now, from the "recent use" record Windows keeps for
    // the privacy indicators in Settings. Nothing is recorded or listened to; only two timestamps are read.
    sealed class PrivacyService
    {
        const string Root = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\";

        public bool Microphone { get; private set; }
        public bool Camera { get; private set; }
        public bool Screen { get; private set; } // Something is capturing or sharing the screen
        public IReadOnlyList<string> ScreenApps { get; private set; } = new List<string>();
        public IReadOnlyList<string> MicrophoneApps { get; private set; } = new List<string>();
        public IReadOnlyList<string> CameraApps { get; private set; } = new List<string>();
        public event Action Changed;
        public event Action<string> AppSeen;              // An app was seen using the microphone, camera or screen
        public Func<string, bool> IsIgnored = name => false; // Apps the user chose not to get a dot for

        readonly DispatcherTimer timer;
        readonly Poller poller = new Poller(); // The registry and the audio devices are asked off the window's thread

        // Reads again now, after the list of ignored apps changed.
        public void Refresh()
        {
            if (timer.IsEnabled) Poll();
        }

        public PrivacyService(Dispatcher dispatcher)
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
            if (Microphone || Camera || Screen)
            {
                Microphone = Camera = Screen = false;
                MicrophoneApps = CameraApps = ScreenApps = new List<string>();
                Changed?.Invoke();
            }
        }

        void Poll()
        {
            poller.Run(Read, found => Apply(found.mic, found.cam, found.screen));
        }

        static (List<string> mic, List<string> cam, List<string> screen) Read()
        {
            List<string> micApps = UsersOf("microphone");
            foreach (string name in AudioCapture.Apps())
                if (!micApps.Contains(name, StringComparer.OrdinalIgnoreCase)) micApps.Add(name);
            List<string> camApps = UsersOf("webcam");
            // Windows records screen capture (sharing in a call, recording) like the microphone: two timestamps per app
            List<string> screenApps = UsersOf("graphicsCaptureProgrammatic");
            foreach (string name in UsersOf("graphicsCaptureWithoutBorder"))
                if (!screenApps.Contains(name, StringComparer.OrdinalIgnoreCase)) screenApps.Add(name);
            screenApps.RemoveAll(n => string.Equals(n, Installer.Name, StringComparison.OrdinalIgnoreCase));
            return (micApps, camApps, screenApps);
        }

        void Apply(List<string> micApps, List<string> camApps, List<string> screenApps)
        {
            // Every app seen is offered in Settings, where one can be ignored (a call app keeps the microphone busy for hours)
            foreach (string name in micApps.Concat(camApps).Concat(screenApps)) AppSeen?.Invoke(name);
            micApps.RemoveAll(n => IsIgnored(n));
            camApps.RemoveAll(n => IsIgnored(n));
            screenApps.RemoveAll(n => IsIgnored(n));

            bool mic = micApps.Count > 0, cam = camApps.Count > 0, screen = screenApps.Count > 0;
            bool same = mic == Microphone && cam == Camera && screen == Screen &&
                        string.Join("|", micApps) == string.Join("|", MicrophoneApps) &&
                        string.Join("|", camApps) == string.Join("|", CameraApps) &&
                        string.Join("|", screenApps) == string.Join("|", ScreenApps);
            if (same) return;
            Microphone = mic;
            Camera = cam;
            Screen = screen;
            MicrophoneApps = micApps;
            CameraApps = camApps;
            ScreenApps = screenApps;
            Changed?.Invoke();
        }

        // The apps using a capability right now, by friendly name. Empty when nothing is using it.
        static List<string> UsersOf(string capability)
        {
            List<string> names = new List<string>();
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Root + capability))
                {
                    if (key == null) return names;
                    CollectInUse(key, false, names);
                    using (RegistryKey desktop = key.OpenSubKey("NonPackaged"))
                        if (desktop != null) CollectInUse(desktop, true, names);
                }
            }
            catch (Exception)
            {
            }
            return names;
        }

        // In use: the last start is recorded and no stop has been recorded since.
        static void CollectInUse(RegistryKey parent, bool desktopApps, List<string> names)
        {
            foreach (string name in parent.GetSubKeyNames())
            {
                if (name == "NonPackaged") continue;
                using (RegistryKey app = parent.OpenSubKey(name))
                {
                    if (app == null) continue;
                    object start = app.GetValue("LastUsedTimeStart"), stop = app.GetValue("LastUsedTimeStop");
                    if (!(start is long s && stop is long e && s > 0 && e == 0)) continue;
                    string friendly = desktopApps ? AppNames.FromPath(name.Replace('#', System.IO.Path.DirectorySeparatorChar)) : AppNames.FromPackage(name);
                    if (!names.Contains(friendly, StringComparer.OrdinalIgnoreCase)) names.Add(friendly);
                }
            }
        }
    }

    // Turns what Windows records about an app (a program path, a store package name, a process id) into the
    // name people know it by, such as "Google Chrome" for chrome.exe.
    static class AppNames
    {
        // Asked from the reading threads and from the local API's
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> cache = new System.Collections.Concurrent.ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public static string FromPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return "?";
            string cached;
            if (cache.TryGetValue(path, out cached)) return cached;
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            try
            {
                FileVersionInfo info = FileVersionInfo.GetVersionInfo(path);
                if (!string.IsNullOrWhiteSpace(info.FileDescription)) name = info.FileDescription.Trim();
                else if (!string.IsNullOrWhiteSpace(info.ProductName)) name = info.ProductName.Trim();
            }
            catch (Exception)
            {
            }
            cache[path] = name;
            return name;
        }

        public static string FromPid(uint pid)
        {
            try
            {
                using (Process process = Process.GetProcessById((int)pid))
                {
                    try { return FromPath(process.MainModule.FileName); }
                    catch (Exception) { return process.ProcessName; }
                }
            }
            catch (Exception)
            {
                return "?";
            }
        }

        // "Microsoft.WindowsCamera_8wekyb3d8bbwe" becomes "Windows Camera".
        public static string FromPackage(string package)
        {
            string name = package ?? "";
            int underscore = name.IndexOf('_');
            if (underscore > 0) name = name.Substring(0, underscore);
            int dot = name.LastIndexOf('.');
            if (dot >= 0 && dot < name.Length - 1) name = name.Substring(dot + 1);
            name = Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", " ");
            return string.IsNullOrWhiteSpace(name) ? package : name;
        }
    }

    // Charger and low-battery alerts on laptops. Does nothing on a PC without a battery.
    sealed class BatteryService
    {
        [StructLayout(LayoutKind.Sequential)]
        struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus, BatteryFlag, BatteryLifePercent, SystemStatusFlag;
            public int BatteryLifeTime, BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll")] static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS status);

        public event Action<string, string, string> Alert; // title, body, kind
        public event Action Changed;

        public bool AlertsOn { get; set; } = true;  // Alerts can be off while the island still shows the charging state
        public bool HasBattery { get; private set; }
        public bool OnAc { get; private set; }
        public int Percent { get; private set; }
        // Plugged in and not yet full: what the island shows as an activity.
        public bool Charging { get { return HasBattery && OnAc && Percent < 100; } }

        readonly DispatcherTimer timer;
        bool known, wasOnAc, wasFull;
        int lowNotified = 100;

        public BatteryService(Dispatcher dispatcher)
        {
            timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher) { Interval = TimeSpan.FromSeconds(20) };
            timer.Tick += (s, e) => Poll();
        }

        public void Start()
        {
            if (timer.IsEnabled) return;
            known = false;
            Poll();
            timer.Start();
        }

        public void Stop() { timer.Stop(); }

        void Poll()
        {
            SYSTEM_POWER_STATUS status;
            if (!GetSystemPowerStatus(out status) || (status.BatteryFlag & 128) != 0 || status.BatteryLifePercent > 100) return; // No battery
            bool onAc = status.ACLineStatus == 1;
            int percent = status.BatteryLifePercent;
            bool full = onAc && percent >= 100;

            bool changed = !HasBattery || onAc != OnAc || percent != Percent;
            HasBattery = true;
            OnAc = onAc;
            Percent = percent;
            if (changed) Changed?.Invoke();

            if (known && AlertsOn)
            {
                if (onAc && !wasOnAc) Alert?.Invoke(Strings.BatteryCharging, percent + "%", "charging");
                else if (!onAc && wasOnAc) Alert?.Invoke(Strings.BatteryUnplugged, percent + "%", "unplugged");
                else if (full && !wasFull) Alert?.Invoke(Strings.BatteryFull, "100%", "full");
                if (!onAc)
                {
                    int level = percent <= 10 ? 10 : percent <= 20 ? 20 : 100;
                    if (level < lowNotified) Alert?.Invoke(Strings.BatteryLow, percent + "%", "low");
                    lowNotified = Math.Min(lowNotified, level);
                }
            }
            if (onAc) lowNotified = 100;
            known = true;
            wasOnAc = onAc;
            wasFull = full;
        }
    }

    // Whether any app is recording from a microphone right now, asked of Windows' audio sessions. This catches
    // apps the privacy record in the registry misses (some web and Electron apps). Only the "active" state of
    // each capture session is read: no audio is opened or heard.
    static class AudioCapture
    {
        const int eCapture = 1, DEVICE_STATE_ACTIVE = 1, AudioSessionStateActive = 1, CLSCTX_ALL = 23;

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class MMDeviceEnumerator { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDeviceEnumerator
        {
            void EnumAudioEndpoints(int dataFlow, int stateMask, out IMMDeviceCollection devices);
        }

        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDeviceCollection
        {
            void GetCount(out int count);
            void Item(int index, out IMMDevice device);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDevice
        {
            void Activate(ref Guid iid, int clsCtx, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object result);
        }

        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionManager2
        {
            void GetAudioSessionControl_(); // Unused slots keep the vtable order
            void GetSimpleAudioVolume_();
            void GetSessionEnumerator(out IAudioSessionEnumerator sessions);
        }

        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionEnumerator
        {
            void GetCount(out int count);
            void GetSession(int index, out IAudioSessionControl2 session);
        }

        [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionControl2
        {
            void GetState(out int state);
            void GetDisplayName_();
            void SetDisplayName_();
            void GetIconPath_();
            void SetIconPath_();
            void GetGroupingParam_();
            void SetGroupingParam_();
            void RegisterAudioSessionNotification_();
            void UnregisterAudioSessionNotification_();
            void GetSessionIdentifier_();
            void GetSessionInstanceIdentifier_();
            void GetProcessId(out uint processId);
        }

        public static List<string> Apps()
        {
            List<string> apps = new List<string>();
            try
            {
                IMMDeviceEnumerator enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
                IMMDeviceCollection devices;
                enumerator.EnumAudioEndpoints(eCapture, DEVICE_STATE_ACTIVE, out devices);
                int count;
                devices.GetCount(out count);
                Guid managerId = typeof(IAudioSessionManager2).GUID;
                for (int i = 0; i < count; i++)
                {
                    IMMDevice device;
                    devices.Item(i, out device);
                    object manager;
                    device.Activate(ref managerId, CLSCTX_ALL, IntPtr.Zero, out manager);
                    IAudioSessionEnumerator sessions;
                    ((IAudioSessionManager2)manager).GetSessionEnumerator(out sessions);
                    int sessionCount;
                    sessions.GetCount(out sessionCount);
                    for (int j = 0; j < sessionCount; j++)
                    {
                        IAudioSessionControl2 session;
                        sessions.GetSession(j, out session);
                        int state;
                        session.GetState(out state);
                        uint pid;
                        session.GetProcessId(out pid);
                        Marshal.ReleaseComObject(session);
                        if (state == AudioSessionStateActive && pid != 0)
                        {
                            string app = AppNames.FromPid(pid);
                            if (!apps.Contains(app, StringComparer.OrdinalIgnoreCase)) apps.Add(app);
                        }
                    }
                    Marshal.ReleaseComObject(sessions);
                    Marshal.ReleaseComObject(manager);
                    Marshal.ReleaseComObject(device);
                }
                Marshal.ReleaseComObject(devices);
                Marshal.ReleaseComObject(enumerator);
            }
            catch (Exception)
            {
            }
            return apps;
        }
    }

    // Tells when a screenshot lands on the clipboard, such as from Print Screen or Win+Shift+S. It does not watch
    // the keyboard and never reads the picture: it only learns that an image arrived and which program put it there.
    sealed class ScreenshotService : IDisposable
    {
        const int WM_CLIPBOARDUPDATE = 0x031D;
        const uint CF_BITMAP = 2, CF_DIB = 8, CF_DIBV5 = 17;
        static readonly string[] Screenshotters = { "explorer", "screenclippinghost", "snippingtool", "screensketch" };

        [DllImport("user32.dll")] static extern bool AddClipboardFormatListener(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
        [DllImport("user32.dll")] static extern IntPtr GetClipboardOwner();
        [DllImport("user32.dll")] static extern bool IsClipboardFormatAvailable(uint format);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

        public event Action Taken;

        HwndSource window;
        DateTime last = DateTime.MinValue;

        public void Start()
        {
            if (window != null) return;
            HwndSourceParameters parameters = new HwndSourceParameters("WindowsIslandClipboard") { ParentWindow = new IntPtr(-3), WindowStyle = 0, Width = 0, Height = 0 };
            window = new HwndSource(parameters);
            window.AddHook(WndProc);
            AddClipboardFormatListener(window.Handle);
        }

        public void Stop()
        {
            if (window == null) return;
            RemoveClipboardFormatListener(window.Handle);
            window.RemoveHook(WndProc);
            window.Dispose();
            window = null;
        }

        public void Dispose() { Stop(); }

        IntPtr WndProc(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (message == WM_CLIPBOARDUPDATE) OnClipboard();
            return IntPtr.Zero;
        }

        void OnClipboard()
        {
            try
            {
                if (!IsClipboardFormatAvailable(CF_BITMAP) && !IsClipboardFormatAvailable(CF_DIB) && !IsClipboardFormatAvailable(CF_DIBV5)) return;
                IntPtr owner = GetClipboardOwner();
                uint pid;
                if (owner == IntPtr.Zero || GetWindowThreadProcessId(owner, out pid) == 0) return;
                string name;
                using (Process process = Process.GetProcessById((int)pid)) name = process.ProcessName.ToLowerInvariant();
                if (Array.IndexOf(Screenshotters, name) < 0) return;
                if (DateTime.Now - last < TimeSpan.FromSeconds(1.5)) return; // A burst of screenshots is one alert
                last = DateTime.Now;
                Taken?.Invoke();
            }
            catch (Exception)
            {
            }
        }
    }
}
