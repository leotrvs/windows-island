using System.IO;
using System.Text;
using Xunit;

namespace WindowsIsland.Tests
{
    public class CodexLogTests
    {
        static string Event(string type)
        {
            return "{\"timestamp\":\"2026-11-08T10:00:00Z\",\"type\":\"event_msg\",\"payload\":{\"type\":\"" + type + "\"}}\n";
        }

        static string Limits(int percent)
        {
            return "{\"type\":\"event_msg\",\"payload\":{\"type\":\"token_count\",\"rate_limits\":{\"primary\":{\"used_percent\":" + percent + "}}}}\n";
        }

        static void Append(Stream stream, string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            stream.Seek(0, SeekOrigin.End);
            stream.Write(bytes, 0, bytes.Length);
        }

        [Fact]
        public void TheLastTaskEventAndLimitsAreRead()
        {
            MemoryStream file = new MemoryStream();
            Append(file, Limits(3) + Event("task_started") + Limits(7));
            CodexLog log = new CodexLog();
            log.Read(file);
            Assert.Equal("task_started", log.Lifecycle);
            Assert.NotNull(log.StartedAt);
            Assert.Contains(":7}", log.Limits);
        }

        [Fact]
        public void WhatIsAppendedLaterUpdatesItAndTheRestIsRemembered()
        {
            MemoryStream file = new MemoryStream();
            Append(file, Limits(3) + Event("task_started"));
            CodexLog log = new CodexLog();
            log.Read(file);
            Append(file, Event("task_complete"));
            log.Read(file);
            Assert.Equal("task_complete", log.Lifecycle);
            Assert.Contains(":3}", log.Limits);
        }

        [Fact]
        public void ACancelledTaskIsNotACompletedOne()
        {
            MemoryStream file = new MemoryStream();
            Append(file, Event("task_started") + Event("turn_aborted"));
            CodexLog log = new CodexLog();
            log.Read(file);
            Assert.Equal("turn_aborted", log.Lifecycle);
        }

        [Fact]
        public void ALineStillBeingWrittenIsReadAgainWhenWhole()
        {
            MemoryStream file = new MemoryStream();
            string complete = Event("task_complete");
            Append(file, Event("task_started") + complete.Substring(0, 20));
            CodexLog log = new CodexLog();
            log.Read(file);
            Assert.Equal("task_started", log.Lifecycle);
            Append(file, complete.Substring(20));
            log.Read(file);
            Assert.Equal("task_complete", log.Lifecycle);
        }

        [Fact]
        public void AnEventFarFromTheEndIsFoundAcrossChunksAndALongLine()
        {
            MemoryStream file = new MemoryStream();
            Append(file, Event("task_started") + new string('x', 1500 * 1024) + "\n" + new string('y', 10) + "\n");
            CodexLog log = new CodexLog();
            log.Read(file);
            Assert.Equal("task_started", log.Lifecycle);
        }

        [Fact]
        public void AShorterFileStartsOver()
        {
            MemoryStream file = new MemoryStream();
            Append(file, Event("task_started") + Limits(3));
            CodexLog log = new CodexLog();
            log.Read(file);
            file.SetLength(0);
            log.Read(file);
            Assert.Null(log.Lifecycle);
            Assert.Null(log.Limits);
        }
    }
}
