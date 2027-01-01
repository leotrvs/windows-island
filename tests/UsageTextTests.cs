using System;
using Xunit;

namespace WindowsIsland.Tests
{
    public class UsageTextTests
    {
        static readonly DateTime Now = new DateTime(2027, 1, 4, 10, 0, 0, DateTimeKind.Local);

        [Fact]
        public void BothLimitsAreRead()
        {
            UsageSnapshot usage = UsageText.Parse("Current session: 12% used · resets Jan 4 at 3pm\nCurrent week (all models): 40% used · resets Jan 8, 9am\n", Now);
            Assert.Equal(12, usage.Session.Percent);
            Assert.Equal(new DateTime(2027, 1, 4, 15, 0, 0), usage.Session.ResetsAt);
            Assert.Equal(40, usage.Weekly.Percent);
        }

        [Fact]
        public void APlanWithOnlyTheWeeklyLimitIsRead()
        {
            UsageSnapshot usage = UsageText.Parse("Current week (all models): 40% used · resets Jan 8, 9am\n", Now);
            Assert.Null(usage.Session.Percent);
            Assert.Equal(40, usage.Weekly.Percent);
        }

        [Fact]
        public void TextWithoutAnyLimitIsNothing()
        {
            Assert.Null(UsageText.Parse("Please run /login", Now));
        }
    }
}
