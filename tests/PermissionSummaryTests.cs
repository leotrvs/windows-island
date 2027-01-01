using System;
using System.IO;
using System.Text.Json;
using Xunit;

namespace WindowsIsland.Tests
{
    public class PermissionSummaryTests
    {
        static string Build(string tool, object args, out bool partial)
        {
            using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(args));
            return PermissionSummary.Build(tool, document.RootElement, out partial);
        }

        [Fact]
        public void ACommandIsShownWholeAndCanBeAllowed()
        {
            string command = "echo " + new string('a', 355) + " && rm -rf /";
            string text = Build("Bash", new { command, description = "list files", timeout = 5 }, out bool partial);
            Assert.Equal(command, text);
            Assert.False(partial);
        }

        [Fact]
        public void ACutCommandCannotBeAllowed()
        {
            string text = Build("Bash", new { command = new string('a', PermissionSummary.MaxLength + 1) }, out bool partial);
            Assert.Equal(PermissionSummary.MaxLength, text.Length);
            Assert.EndsWith("…", text);
            Assert.True(partial);
        }

        [Fact]
        public void EveryArgumentIsShown()
        {
            string text = Build("Write", new { file_path = "a.txt", content = "one\ntwo" }, out bool partial);
            Assert.Equal("a.txt ⏎ content: one ⏎ two", text);
            Assert.False(partial);
            Build("Write", new { file_path = "a.txt", content = new string('x', 3000) }, out partial);
            Assert.True(partial);
        }

        [Fact]
        public void AnMcpDescriptionIsAnArgumentLikeAnyOther()
        {
            string text = Build("mcp__x__create", new { url = "u", description = "d" }, out _);
            Assert.Equal("u ⏎ description: d", text);
        }

        [Fact]
        public void RawArgumentsAndQuestionsAreNotEnoughToAllow()
        {
            Build("mcp__x__y", new { id = 1 }, out bool partial);
            Assert.True(partial);
            Build("AskUserQuestion", new { questions = new[] { new { question = "Which?" } } }, out partial);
            Assert.True(partial);
        }
    }

    public class SafeFileTests
    {
        [Fact]
        public void ReplacesTheFileAndLeavesNoTemp()
        {
            string path = Path.Combine(Path.GetTempPath(), "island-safe-" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                SafeFile.Write(path, "first, and longer");
                SafeFile.Write(path, "second");
                Assert.Equal("second", File.ReadAllText(path));
                Assert.False(File.Exists(path + ".tmp"));
            }
            finally { File.Delete(path); }
        }
    }
}
