using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace WindowsIsland
{
    // What one Codex session file says: the last task event and the last rate-limit record. It remembers how far it has
    // read, so a file that grows is not read from the start again. Apart from CodexService so it can be tested.
    sealed class CodexLog
    {
        const int ChunkBytes = 512 * 1024;
        const int MaxScanBytes = 16 * 1024 * 1024;

        public string Lifecycle { get; private set; } // "task_started", "task_complete", "turn_aborted" or null
        public DateTime? StartedAt { get; private set; }
        public string Limits { get; private set; }     // The whole line of the last record with used percentages

        long done; // Read up to here: the byte after the last complete line

        // Reads what was appended since the last call, from the end in chunks, until it has both or reaches what was read
        // before (or gives up after a few MB).
        public void Read(Stream stream)
        {
            long end = stream.Length;
            if (end < done) // Rewritten: start over
            {
                done = 0;
                Lifecycle = null;
                StartedAt = null;
                Limits = null;
            }
            long from = done, lastBreak = -1, scanned = 0;
            string lifecycle = null, limits = null, carry = "";
            DateTime? startedAt = null;
            while (end > from && scanned < MaxScanBytes && (lifecycle == null || limits == null))
            {
                int size = (int)Math.Min(ChunkBytes, end - from);
                long start = end - size;
                byte[] buffer = new byte[size];
                stream.Position = start;
                int read = 0;
                while (read < size)
                {
                    int n = stream.Read(buffer, read, size - read);
                    if (n <= 0) break;
                    read += n;
                }
                end = start;
                scanned += size;
                if (lastBreak < 0 && read > 0)
                {
                    int at = Array.LastIndexOf(buffer, (byte)'\n', read - 1);
                    if (at >= 0) lastBreak = start + at;
                }

                string text = Encoding.UTF8.GetString(buffer, 0, read) + carry;
                carry = "";
                if (start > from) // The first line is cut: kept for the chunk before
                {
                    int firstBreak = text.IndexOf('\n');
                    if (firstBreak < 0) { carry = text; continue; }
                    carry = text.Substring(0, firstBreak);
                    text = text.Substring(firstBreak + 1);
                }

                string[] lines = text.Split('\n');
                for (int i = lines.Length - 1; i >= 0 && (lifecycle == null || limits == null); i--)
                {
                    string line = lines[i];
                    if (line.IndexOf("\"event_msg\"", StringComparison.Ordinal) < 0) continue;
                    if (lifecycle == null)
                    {
                        if (Has(line, "\"task_started\"")) { lifecycle = "task_started"; startedAt = Timestamp(line); }
                        else if (Has(line, "\"task_complete\"")) lifecycle = "task_complete";
                        else if (Has(line, "\"turn_aborted\"")) lifecycle = "turn_aborted";
                    }
                    if (limits == null && Has(line, "\"rate_limits\"") && Has(line, "\"used_percent\"")) limits = line;
                }
            }
            if (lastBreak >= 0) done = lastBreak + 1;
            if (lifecycle != null) { Lifecycle = lifecycle; StartedAt = startedAt; }
            if (limits != null) Limits = limits;
        }

        static bool Has(string line, string what)
        {
            return line.IndexOf(what, StringComparison.Ordinal) >= 0;
        }

        static DateTime? Timestamp(string line)
        {
            try
            {
                using (JsonDocument document = JsonDocument.Parse(line))
                {
                    JsonElement ts;
                    DateTimeOffset parsed;
                    if (document.RootElement.TryGetProperty("timestamp", out ts) && ts.ValueKind == JsonValueKind.String &&
                        DateTimeOffset.TryParse(ts.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                        return parsed.LocalDateTime;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }
    }
}
