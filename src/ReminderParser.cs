using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace WindowsIsland
{
    // Turns what the user types ("call John 3pm", "em 20 min tomar remédio", "завтра 9:00 встреча") into a text and a moment.
    // Pure logic, no window and no clock of its own: the caller gives "now". Understands English, Portuguese, Spanish and Russian.
    static class ReminderParser
    {
        public sealed class Result
        {
            public bool Ok;
            public string Text;   // What to be reminded of, without the time words
            public DateTime When; // Local time
        }

        const RegexOptions Opts = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

        // "em 20 min", "daqui a 2 horas", "in 20 minutes", "en 20 minutos", "через 20 минут", "in an hour",
        // and hours with a rest: "em 1h30", "daqui a 1 hora e meia", "in an hour and a half", "через полтора часа"
        const string MinuteWord = @"(?:minutos?|minutes?|mins?|min|m|мин(?:уту|уты|ут)?)";
        static readonly Regex Relative = new Regex(
            @"(?<![\p{L}\d])(?:daqui\s+a|dentro\s+de|em|in|en|через)\s+(?:(?<n>\d{1,3}|um|uma|una|an|a|один|одну)(?<half>\s+and\s+a\s+half)?|(?<ru>полтора))?\s*" +
            @"(?<u>minutos?|minutes?|mins?|мин(?:уту|уты|ут)?|horas?|hours?|hrs?|h|час(?:а|ов)?)(?![\p{L}])" +
            @"(?:(?<x>\d{2})(?:\s*" + MinuteWord + @")?" +
            @"|\s*(?:(?:e|and|y|и)\s+)?(?<x>\d{1,2})\s*" + MinuteWord +
            @"|\s+(?:e|and|y|и)\s+(?<x>\d{2})" +
            @"|(?<half>\s+(?:(?:e|y)\s+(?:meia|media)|and\s+a\s+half|с\s+половиной)))?(?![\p{L}\d])", Opts);

        // "em 2 dias", "in 3 days", "en 2 días", "через 2 дня"
        static readonly Regex DaysAhead = new Regex(
            @"(?<![\p{L}\d])(?:daqui\s+a|dentro\s+de|em|in|en|через)\s+(?<n>\d{1,3}|um|uma|una|un|one|a)\s*(?:dias?|days?|d[íi]as?|дней|дня|день)(?![\p{L}])", Opts);

        // The part of the day: "da tarde", "de manhã", "in the evening", "por la mañana", "вечера"
        static readonly Regex Part = new Regex(
            @"(?<![\p{L}\d])(?:(?<morning>(?:da|de|pela)\s+manh[ãa]|in\s+the\s+morning|(?:de|por|a)\s+la\s+ma[ñn]ana|утром|(?<only>утра))" +
            @"|(?<afternoon>(?:da|de|pela)\s+tarde|à\s+tarde|in\s+the\s+afternoon|(?:de|por|a)\s+la\s+tarde|дн[её]м|(?<only>дня))" +
            @"|(?<evening>in\s+the\s+evening|вечером|(?<only>вечера))" +
            @"|(?<night>(?:da|de|pela)\s+noite|à\s+noite|at\s+night|(?:de|por|a)\s+la\s+noche|ночью|(?<only>ночи))" +
            @"|(?<dawn>(?:da|de)\s+madrugada))(?![\p{L}\d])", Opts);

        // The time right before a part of the day ("às 3 da tarde", "8h da noite", "3h30 da manhã")
        static readonly Regex TimeBefore = new Regex(
            @"(?:(?<![\p{L}\d])(?:às|as|à|at|a\s+las?|в|к)\s+)?(?<![\d:/.,])(?<h>\d{1,2})" +
            @"(?::(?<m>\d{2})(?:\s*(?<ap>am|pm))?|\s*(?:horas?|hrs?|hs|h|часов|часа|час|o'clock)(?:\s*(?<m>\d{2}))?|\s*(?<ap>a\.?m\.?|p\.?m\.?))?" +
            @"(?:\s+(?:e\s+(?<half>meia)|y\s+(?<half>media)))?[\s,]*$", Opts);

        static readonly Regex TimeAfter = new Regex(@"^[\s,]*(?:às|as|at|a\s+las?|в|к)\s+\d", Opts);

        static readonly Regex NoonMidnight = new Regex(
            @"(?<![\p{L}\d])(?:(?<noon>ao\s+meio[\s-]?dia|meio-dia|(?:at\s+)?(?:noon|midday)|(?:al?\s+)?mediod[íi]a|(?:в\s+)?полдень)" +
            @"|(?<midnight>(?:à\s+)?meia[\s-]noite|(?:at\s+)?midnight|(?:a\s+)?medianoche|(?:в\s+)?полночь))(?![\p{L}\d])", Opts);

        // After an "h" time, these make it a length ("2h de estacionamento"): another time in the text wins
        static readonly Regex Duration = new Regex(@"^\s+(?:de|of)\s", Opts);

        // The word for a day ("depois de amanhã" before "amanhã", so the longer one wins)
        static readonly Regex DayWord = new Regex(@"(?<![\p{L}\d])(?<d>depois\s+de\s+amanh[ãa]|(?:the\s+)?day\s+after\s+tomorrow|pasado\s+ma[ñn]ana|послезавтра|amanh[ãa]|tomorrow|ma[ñn]ana|завтра|hoje|today|hoy|сегодня)(?![\p{L}\d])", Opts);

        // A day of the week, with the preposition that goes with it ("na sexta", "on friday", "el viernes", "в пятницу")
        static readonly Regex Weekday = new Regex(@"(?<![\p{L}\d])(?:(?:na|no|on|el|в|во)\s+)?(?<w>segunda|ter[çc]a|quarta|quinta|sexta|s[áa]bado|domingo|monday|tuesday|wednesday|thursday|friday|saturday|sunday|lunes|martes|mi[ée]rcoles|jueves|viernes|понедельник|вторник|сред[ау]|четверг|пятниц[ау]|суббот[ау]|воскресенье)(?:-feira)?(?![\p{L}\d])(?!\s+(?:via|vez|parte|temporada|chance|op[çc][ãa]o|m[ãa]o|s[ée]rie|edi[çc][ãa]o)(?![\p{L}]))", Opts);

        // A date: "28/11", "28/11/2026", "dia 28/11" (day first, as the list shows it)
        static readonly Regex DateNum = new Regex(@"(?<![\p{L}\d/])(?:(?:dia|day|el|on)\s+)?(?<d>\d{1,2})/(?<mo>\d{1,2})(?:/(?<y>\d{2}|\d{4}))?(?![\d/])", Opts);

        const int DefaultHour = 9; // A day without a time ("amanhã reunião", "sexta dentista"): in the morning

        const string Prep = @"(?:(?<![\p{L}\d])(?:às|as|à|at|a\s+las?|a|в|во|к)\s+)?";

        static readonly Regex Colon = new Regex(Prep + @"(?<![\d:])(?<h>\d{1,2}):(?<m>\d{2})(?![\d:])(?:\s*(?<ap>am|pm)(?![\p{L}]))?", Opts);
        static readonly Regex HourH = new Regex(Prep + @"(?<![\d:])(?<h>\d{1,2})\s?(?:h(?:rs?|s)?|час(?:а|ов)?)(?:(?<m>\d{2})(?!\d)|(?![\p{L}\d]))", Opts);
        static readonly Regex AmPm = new Regex(Prep + @"(?<![\d:])(?<h>\d{1,2})\s*(?<ap>a\.?m\.?|p\.?m\.?)(?![\p{L}])", Opts);
        static readonly Regex Bare = new Regex(@"(?<![\p{L}\d])(?:às|as|à|at|a\s+las?|в|к)\s+(?<h>\d{1,2})(?![\d:\p{L}])", Opts);

        // "remind me to", "lembre-me de"...: not part of what is to be remembered
        static readonly Regex Lead = new Regex(@"^\s*(?:remind\s+me\s+(?:to\s+)?|me\s+lembre\s+(?:de\s+)?|lembre-me\s+(?:de\s+)?|lembrar\s+(?:de\s+)?|recu[ée]rdame\s+(?:que\s+)?|recordarme\s+|напомни(?:\s+мне)?\s+)", Opts);

        public static Result Parse(string input, DateTime now)
        {
            Result fail = new Result();
            if (string.IsNullOrWhiteSpace(input)) return fail;
            string text = input.Trim();

            Match rel = Relative.Match(text);
            if (rel.Success)
            {
                string n = rel.Groups["n"].Value;
                int amount = 1;
                if (n.Length > 0 && char.IsDigit(n[0])) amount = int.Parse(n, CultureInfo.InvariantCulture);
                else if (n.Length == 0 && !rel.Groups["ru"].Success) amount = 0; // "em min": no number, no article
                string unit = rel.Groups["u"].Value.ToLowerInvariant();
                bool minutes = unit.StartsWith("min", StringComparison.Ordinal) || unit.StartsWith("мин", StringComparison.Ordinal);
                if (amount > 0 && amount <= (minutes ? 24 * 60 : 24 * 7))
                {
                    int extra = 0, length = rel.Length;
                    if (minutes) length = rel.Groups["u"].Index + rel.Groups["u"].Length - rel.Index; // A rest belongs to hours only
                    else
                    {
                        if (rel.Groups["x"].Success) extra = int.Parse(rel.Groups["x"].Value, CultureInfo.InvariantCulture);
                        if (rel.Groups["half"].Success || rel.Groups["ru"].Success) extra = 30;
                    }
                    DateTime when = minutes ? now.AddMinutes(amount) : now.AddHours(amount).AddMinutes(extra);
                    return Done(text, rel.Index, length, when);
                }
            }

            // The day: "em 2 dias", a word ("amanhã"), a weekday ("sexta") or a date ("28/11"). It is blanked out (same length,
            // so the indexes stay right) before looking for the time, so "28/11" is never read as a time. Parts of the day are
            // blanked for this first look: the "mañana" of "por la mañana" is not tomorrow.
            Match ahead = DaysAhead.Match(text);
            string days = ahead.Success ? Blank(text, ahead) : text;
            List<Match> parts = new List<Match>();
            foreach (Match m in Part.Matches(days)) parts.Add(m);
            string dayText = days;
            foreach (Match m in parts) dayText = Blank(dayText, m);

            Match day = null;
            DateTime? date = null;
            bool explicitDay = false; // A day other than today was named: a time already gone is not pushed to tomorrow
            bool byWord = false, byWeekday = false;
            Match word = DayWord.Match(dayText);
            Match weekday = Weekday.Match(dayText);
            Match numeric = DateNum.Match(dayText);
            if (ahead.Success)
            {
                string n = ahead.Groups["n"].Value;
                int add = char.IsDigit(n[0]) ? int.Parse(n, CultureInfo.InvariantCulture) : 1;
                if (add > 0) { day = ahead; date = now.Date.AddDays(add); explicitDay = true; }
            }
            if (day != null) { }
            else if (word.Success)
            {
                string d = word.Groups["d"].Value.ToLowerInvariant();
                int add = d == "hoje" || d == "today" || d == "hoy" || d == "сегодня" ? 0
                    : d.StartsWith("depois", StringComparison.Ordinal) || d.Contains("after") || d.StartsWith("pasado", StringComparison.Ordinal) || d == "послезавтра" ? 2 : 1;
                day = word; date = now.Date.AddDays(add); explicitDay = add > 0; byWord = true;
            }
            else if (numeric.Success)
            {
                if (!TryDate(numeric, now, out DateTime on)) return fail; // "31/02", or a day already gone: not today at that hour
                day = numeric; date = on; explicitDay = on > now.Date;
            }
            else if (weekday.Success)
            {
                int target = WeekdayNumber(weekday.Groups["w"].Value.ToLowerInvariant());
                int until = ((target - (int)now.DayOfWeek) + 7) % 7;
                day = weekday; date = now.Date.AddDays(until); explicitDay = until > 0; byWeekday = true;
            }

            string search = day == null ? text : Blank(text, day);

            // When a time would be in the past: the day it moves to, or null when it is not a reminder
            DateTime? Place(int hour, int minute)
            {
                DateTime when = (date ?? now.Date).AddHours(hour).AddMinutes(minute);
                if (when > now) return when;
                if (!explicitDay && (day == null || byWord)) return when.AddDays(1); // A time already gone today means tomorrow
                if (byWeekday) return when.AddDays(7);                              // "sexta 10h" on a Friday at 11: next Friday
                return null;                                                        // A date in the past
            }

            // A time followed by its part of the day ("3 da tarde") settles it
            foreach (Match part in parts)
            {
                Match t = TimeBefore.Match(search.Substring(0, part.Index));
                if (!t.Success || !TryTime(t, PartName(part), out int hour, out int minute)) continue;
                DateTime? when = Place(hour, minute);
                if (when != null) return Done(search, t.Index, part.Index + part.Length - t.Index, when.Value, text);
            }

            // A part of the day beside the day ("amanhã à noite") or before a time ("à tarde às 3")
            string period = null;
            foreach (Match part in parts)
            {
                if (part.Groups["only"].Success) continue; // "вечера" only follows a number
                if (!(day != null && Beside(text, day, part)) && !TimeAfter.IsMatch(text.Substring(part.Index + part.Length))) continue;
                period = PartName(part);
                search = Blank(search, part);
                break;
            }

            foreach (bool skipDurations in new[] { true, false })
                foreach (Regex pattern in new[] { Colon, HourH, AmPm, Bare, NoonMidnight })
                {
                    foreach (Match m in pattern.Matches(search))
                    {
                        if (skipDurations && pattern == HourH && Duration.IsMatch(search.Substring(m.Index + m.Length))) continue;
                        int hour, minute;
                        if (pattern == NoonMidnight) { hour = m.Groups["noon"].Success ? 12 : 0; minute = 0; }
                        else if (!TryTime(m, period, out hour, out minute)) continue;
                        DateTime? when = Place(hour, minute);
                        if (when != null) return Done(search, m.Index, m.Length, when.Value, text);
                    }
                }

            // A day was named but no time: in the morning of that day, or in the part of the day given
            // (not today without a part: "hoje" alone says nothing)
            if (day != null && (explicitDay || period != null))
            {
                DateTime when = date.Value.AddHours(DefaultHourOf(period));
                if (when > now) return Done(search, 0, 0, when, text);
            }
            return fail;
        }

        static string Blank(string text, Match m)
        {
            return text.Substring(0, m.Index) + new string(' ', m.Length) + text.Substring(m.Index + m.Length);
        }

        // Nothing but spaces and punctuation between the two
        static bool Beside(string text, Match a, Match b)
        {
            int from = Math.Min(a.Index + a.Length, b.Index + b.Length), to = Math.Max(a.Index, b.Index);
            for (int i = from; i < to; i++)
                if (!char.IsWhiteSpace(text[i]) && text[i] != ',' && text[i] != '-') return false;
            return true;
        }

        static string PartName(Match part)
        {
            foreach (string name in new[] { "morning", "afternoon", "evening", "night", "dawn" })
                if (part.Groups[name].Success) return name;
            return null;
        }

        static int DefaultHourOf(string period)
        {
            return period == "afternoon" ? 15 : period == "evening" || period == "night" ? 20 : period == "dawn" ? 5 : DefaultHour;
        }

        // The hour and minute of a match, moved to the part of the day when there is no am or pm
        static bool TryTime(Match m, string period, out int hour, out int minute)
        {
            hour = int.Parse(m.Groups["h"].Value, CultureInfo.InvariantCulture);
            minute = m.Groups["m"].Success && m.Groups["m"].Length > 0 ? int.Parse(m.Groups["m"].Value, CultureInfo.InvariantCulture)
                : m.Groups["half"].Success ? 30 : 0;
            string ap = m.Groups["ap"].Success ? m.Groups["ap"].Value.Replace(".", "").ToLowerInvariant() : "";
            if (minute > 59) return false;
            if (ap.Length > 0)
            {
                if (hour < 1 || hour > 12) return false;
                if (ap == "pm" && hour < 12) hour += 12;
                else if (ap == "am" && hour == 12) hour = 0;
                return true;
            }
            if (hour > 23) return false;
            if (period == "afternoon" && hour >= 1 && hour <= 8) hour += 12;
            else if (period == "evening" && hour >= 1 && hour <= 11) hour += 12;
            else if (period == "night" && hour >= 5 && hour <= 11) hour += 12;
            if ((period == "evening" || period == "night" || period == "dawn") && hour == 12) hour = 0;
            return true;
        }

        static bool TryDate(Match m, DateTime now, out DateTime date)
        {
            date = default;
            int d = int.Parse(m.Groups["d"].Value, CultureInfo.InvariantCulture);
            int mo = int.Parse(m.Groups["mo"].Value, CultureInfo.InvariantCulture);
            int y = now.Year;
            bool yearGiven = m.Groups["y"].Success && m.Groups["y"].Length > 0;
            if (yearGiven) { y = int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture); if (y < 100) y += 2000; }
            if (mo < 1 || mo > 12 || d < 1 || d > DateTime.DaysInMonth(y, mo)) return false;
            date = new DateTime(y, mo, d);
            if (!yearGiven && date < now.Date) // "05/01" in November: next January
            {
                if (d > DateTime.DaysInMonth(y + 1, mo)) return false;
                date = new DateTime(y + 1, mo, d);
            }
            return date >= now.Date;
        }

        static int WeekdayNumber(string w)
        {
            if (w.StartsWith("seg") || w.StartsWith("mon") || w.StartsWith("lun") || w.StartsWith("пон")) return 1;
            if (w.StartsWith("ter") || w.StartsWith("tue") || w.StartsWith("mar") || w.StartsWith("вто")) return 2;
            if (w.StartsWith("qua") || w.StartsWith("wed") || w.StartsWith("mi") || w.StartsWith("сре")) return 3;
            if (w.StartsWith("qui") || w.StartsWith("thu") || w.StartsWith("jue") || w.StartsWith("чет")) return 4;
            if (w.StartsWith("sex") || w.StartsWith("fri") || w.StartsWith("vie") || w.StartsWith("пят")) return 5;
            if (w.StartsWith("s") && w.Length > 1 && (w[1] == 'á' || w[1] == 'a') || w.StartsWith("суб")) return 6;
            return 0; // domingo, sunday, воскресенье
        }

        static Result Done(string text, int index, int length, DateTime when, string original = null)
        {
            string rest = text.Remove(index, length); // The day was already blanked out by the caller
            return new Result { Ok = true, Text = Clean(rest, original ?? text), When = when };
        }

        static string Clean(string rest, string original)
        {
            rest = Lead.Replace(rest, "");
            rest = Regex.Replace(rest, @"\s+", " ");
            rest = Regex.Replace(rest, @"\s+([,;.])", "$1").Trim();
            rest = rest.Trim(' ', ',', '-', '–', '—', ':', ';', '.');
            // A preposition left hanging at either end ("ligar pro João às")
            rest = Regex.Replace(rest, @"(?:^|\s)(?:às|as|à|at|em|in|en|в|во|к)$", "", Opts).Trim(' ', ',', '-', ':', ';');
            return rest.Length > 0 ? rest : original.Trim();
        }
    }
}
