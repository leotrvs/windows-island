using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WindowsIsland
{
    sealed class UsageWindow
    {
        public int? Percent;
        public DateTime? ResetsAt;

        // Claude Code only reports again after its next response, so a passed window counts as reset.
        public int EffectivePercent
        {
            get { return ResetsAt.HasValue && ResetsAt.Value <= DateTime.Now ? 0 : Percent ?? 0; }
        }

        public DateTime? EffectiveReset
        {
            get { return ResetsAt.HasValue && ResetsAt.Value <= DateTime.Now ? null : ResetsAt; }
        }
    }

    sealed class UsageSnapshot
    {
        public UsageWindow Session;
        public UsageWindow Weekly;
        public DateTime TakenUtc;
    }

    // The text of Claude Code's /usage, apart from running it so it can be tested.
    static class UsageText
    {
        const int OldestResetDays = 30; // The output has no year, so an older date belongs to next year.

        static readonly Regex Percent = new Regex(@":\s*(\d+)%");
        static readonly Regex Reset = new Regex(
            @"resets\s+([a-z]{3})\s+(\d{1,2}),?\s+(?:at\s+)?(\d{1,2})(?::(\d{2}))?\s*(am|pm)", RegexOptions.IgnoreCase);

        // Some plans have no 5-hour window, only the weekly one: a missing window has no percent. Null when neither is there.
        public static UsageSnapshot Parse(string text, DateTime now)
        {
            UsageWindow session = ParseWindow(text, "Current session", now);
            UsageWindow weekly = ParseWindow(text, "Current week (all models)", now);
            if (session == null && weekly == null) return null;
            return new UsageSnapshot
            {
                Session = session ?? new UsageWindow(),
                Weekly = weekly ?? new UsageWindow(),
                TakenUtc = DateTime.UtcNow,
            };
        }

        // A line with no reset time means the window has not started yet.
        static UsageWindow ParseWindow(string text, string label, DateTime now)
        {
            int start = text.IndexOf(label, StringComparison.Ordinal);
            if (start < 0) return null;
            int end = text.IndexOf('\n', start);
            string line = end < 0 ? text.Substring(start) : text.Substring(start, end - start);

            Match percent = Percent.Match(line);
            if (!percent.Success) return null;
            return new UsageWindow
            {
                Percent = int.Parse(percent.Groups[1].Value, CultureInfo.InvariantCulture),
                ResetsAt = ParseReset(line, now),
            };
        }

        static DateTime? ParseReset(string line, DateTime now)
        {
            Match match = Reset.Match(line);
            if (!match.Success) return null;

            int month = 1 + Array.FindIndex(CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames,
                name => name.Equals(match.Groups[1].Value, StringComparison.OrdinalIgnoreCase));
            int day = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            int hour = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture) % 12;
            if (match.Groups[5].Value.Equals("pm", StringComparison.OrdinalIgnoreCase)) hour += 12;
            int minute = match.Groups[4].Success ? int.Parse(match.Groups[4].Value, CultureInfo.InvariantCulture) : 0;
            if (month == 0 || day < 1 || day > DateTime.DaysInMonth(now.Year, month) || minute > 59) return null;

            DateTime resetsAt = new DateTime(now.Year, month, day, hour, minute, 0, DateTimeKind.Local);
            return resetsAt < now.AddDays(-OldestResetDays) ? resetsAt.AddYears(1) : resetsAt;
        }
    }
}
