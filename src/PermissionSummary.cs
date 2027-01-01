using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WindowsIsland
{
    // What the permission card shows of a request. Pure logic, used by the hook and by the local API.
    static class PermissionSummary
    {
        public const int MaxLength = 1800; // Shown whole (it scrolls in the island) up to here, on both sides

        // Only the technical fields lead the summary: a description is text the model wrote for itself
        static readonly string[] Keys = { "command", "file_path", "path", "url", "query", "sql", "notebook_path", "pattern" };

        // partial: the text is cut, or may not be the whole story, so Allow must not be offered
        public static string Build(string tool, JsonElement args, out bool partial)
        {
            bool technical = true;
            string text;
            if (tool == "AskUserQuestion") { text = Questions(args); technical = false; }
            else text = Arguments(tool, args, out technical);
            // One line: line breaks are shown, runs of spaces are folded before anything is cut
            text = Regex.Replace(text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", " \u23CE "), @"[ \t]{2,}", " ").Trim();
            bool cut = text.Length > MaxLength;
            partial = !technical || cut;
            return cut ? text.Substring(0, MaxLength - 1) + "\u2026" : text;
        }

        // A question Claude asks: the questions and their options, as plain words (the answer is given in Claude)
        static string Questions(JsonElement args)
        {
            try
            {
                JsonElement questions;
                if (args.ValueKind != JsonValueKind.Object || !args.TryGetProperty("questions", out questions) || questions.ValueKind != JsonValueKind.Array) return args.GetRawText();
                List<string> parts = new List<string>();
                foreach (JsonElement q in questions.EnumerateArray())
                {
                    JsonElement text, options;
                    string line = q.TryGetProperty("question", out text) && text.ValueKind == JsonValueKind.String ? text.GetString() : "";
                    if (q.TryGetProperty("options", out options) && options.ValueKind == JsonValueKind.Array)
                    {
                        List<string> labels = new List<string>();
                        foreach (JsonElement option in options.EnumerateArray())
                        {
                            JsonElement label;
                            if (option.TryGetProperty("label", out label) && label.ValueKind == JsonValueKind.String) labels.Add(label.GetString());
                        }
                        if (labels.Count > 0) line += " (" + string.Join(" / ", labels) + ")";
                    }
                    if (line.Length > 0) parts.Add(line);
                }
                return parts.Count > 0 ? string.Join(" · ", parts) : args.GetRawText();
            }
            catch (Exception)
            {
                return args.GetRawText();
            }
        }

        // What the user needs to see to decide: the command, file, address or query, then every other argument by name.
        static string Arguments(string tool, JsonElement args, out bool technical)
        {
            technical = true;
            if (args.ValueKind != JsonValueKind.Object) return args.ValueKind == JsonValueKind.String ? args.GetString() : args.GetRawText();
            foreach (string key in Keys)
            {
                JsonElement value;
                if (!args.TryGetProperty(key, out value) || value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString())) continue;
                List<string> parts = new List<string> { value.GetString() };
                bool shell = tool == "Bash" || tool == "PowerShell";
                foreach (JsonProperty other in args.EnumerateObject())
                {
                    if (other.Name == key || (shell && (other.Name == "description" || other.Name == "timeout"))) continue;
                    parts.Add(other.Name + ": " + (other.Value.ValueKind == JsonValueKind.String ? other.Value.GetString() : other.Value.GetRawText()));
                }
                return string.Join("\n", parts);
            }
            technical = false; // The arguments as they are, which may not be the whole story: look in Claude
            return args.GetRawText();
        }
    }
}
