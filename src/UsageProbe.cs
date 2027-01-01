using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace WindowsIsland
{
    // Reads the limits from Claude Code's own /usage command. It makes no model call and spends no
    // tokens, and Claude Code uses its own login: the island never sees it.
    static class UsageProbe
    {
        const string Arguments = "-p /usage --output-format text --no-session-persistence";
        const int TimeoutMs = 30 * 1000;
        public static bool ClaudeFound { get; private set; } = true;

        public static UsageSnapshot Run()
        {
            try
            {
                string text = ReadOutput();
                if (text == null) return null;
                return UsageText.Parse(text, DateTime.Now);
            }
            catch (Exception)
            {
                return null; // Tried again later; the last numbers stay on screen.
            }
        }

        static string ReadOutput()
        {
            ProcessStartInfo start = NewStartInfo();
            ClaudeFound = start != null;
            if (start == null) return null;
            start.UseShellExecute = false;
            start.CreateNoWindow = true;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.StandardOutputEncoding = Encoding.UTF8;
            start.WorkingDirectory = Path.GetTempPath(); // Outside any project, so none of its settings apply.

            using (Process process = Process.Start(start))
            {
                Task<string> output = process.StandardOutput.ReadToEndAsync();
                process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(TimeoutMs))
                {
                    try { process.Kill(true); } catch (Exception) { }
                    return null;
                }
                return process.ExitCode == 0 ? output.Result : null;
            }
        }

        static ProcessStartInfo NewStartInfo()
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string installed = Path.Combine(home, ".local", "bin", "claude.exe");
            if (File.Exists(installed)) return new ProcessStartInfo(installed, Arguments);

            foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
            {
                if (folder.Length == 0 || folder.IndexOfAny(Path.GetInvalidPathChars()) >= 0) continue;
                string exe = Path.Combine(folder, "claude.exe");
                if (File.Exists(exe)) return new ProcessStartInfo(exe, Arguments);
                string script = Path.Combine(folder, "claude.cmd"); // An npm install
                if (File.Exists(script)) return new ProcessStartInfo("cmd.exe", "/c \"\"" + script + "\" " + Arguments + "\"");
            }
            return null;
        }
    }
}
