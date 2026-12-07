using Xunit;

namespace WindowsIsland.Tests
{
    public class CloudflareFeedTests
    {
        const string Workers = "{\"success\":true,\"result\":[" +
            "{\"build_uuid\":\"old\",\"status\":\"stopped\",\"build_outcome\":\"success\",\"created_on\":\"2026-12-05T10:00:00Z\",\"build_trigger_metadata\":{\"branch\":\"main\",\"commit_message\":\"old one\"}}," +
            "{\"build_uuid\":\"new\",\"status\":\"running\",\"build_outcome\":null,\"created_on\":\"2026-12-06T10:00:00Z\",\"build_trigger_metadata\":{\"branch\":\"dev\",\"commit_message\":\"Fix the header\\n\\nlong body\"}}]}";

        const string Pages = "{\"success\":true,\"result\":[" +
            "{\"id\":\"a\",\"created_on\":\"2026-12-06T10:00:00Z\",\"latest_stage\":{\"name\":\"deploy\",\"status\":\"success\"},\"deployment_trigger\":{\"metadata\":{\"branch\":\"main\",\"commit_message\":\"ship\"}}}," +
            "{\"id\":\"b\",\"created_on\":\"2026-12-06T09:00:00Z\",\"latest_stage\":{\"name\":\"build\",\"status\":\"failure\"}}]}";

        static CloudflareBuild Build(string id, CloudflareState state) { return new CloudflareBuild { Id = id, State = state }; }

        [Theory]
        [InlineData(0, "0s")]
        [InlineData(45, "45s")]
        [InlineData(134, "2m 14s")]
        [InlineData(3900, "1h 05m")]
        [InlineData(-5, "0s")]
        public void ADurationIsShort(int seconds, string expected)
        {
            Assert.Equal(expected, CloudflareFeed.Duration(System.TimeSpan.FromSeconds(seconds)));
        }

        [Fact]
        public void ARunningBuildCountsFromItsStartAndAFinishedOneStops()
        {
            System.DateTime start = new System.DateTime(2026, 12, 6, 10, 0, 0, System.DateTimeKind.Utc);
            CloudflareBuild running = new CloudflareBuild { Created = start };
            Assert.Equal(System.TimeSpan.FromSeconds(134), running.Elapsed(start.AddSeconds(134)));
            CloudflareBuild done = new CloudflareBuild { Created = start, Finished = start.AddSeconds(90) };
            Assert.Equal(System.TimeSpan.FromSeconds(90), done.Elapsed(start.AddHours(3)));
            Assert.Equal(System.TimeSpan.Zero, running.Elapsed(start.AddSeconds(-10)));
        }

        [Fact]
        public void TheFinishTimeIsReadFromWorkersAndPages()
        {
            string w = "{\"result\":[{\"build_uuid\":\"x\",\"build_outcome\":\"success\",\"created_on\":\"2026-12-06T10:00:00Z\",\"stopped_on\":\"2026-12-06T10:02:14Z\"}]}";
            Assert.Equal(System.TimeSpan.FromSeconds(134), CloudflareFeed.ParseWorkers(w).Elapsed(System.DateTime.UtcNow));
            string p = "{\"result\":[{\"id\":\"a\",\"created_on\":\"2026-12-06T10:00:00Z\",\"latest_stage\":{\"name\":\"deploy\",\"status\":\"success\",\"ended_on\":\"2026-12-06T10:01:00Z\"}}]}";
            Assert.Equal(System.TimeSpan.FromSeconds(60), CloudflareFeed.ParsePages(p).Elapsed(System.DateTime.UtcNow));
        }

        [Fact]
        public void TheNewestWorkersBuildIsRead()
        {
            CloudflareBuild build = CloudflareFeed.ParseWorkers(Workers);
            Assert.Equal("new", build.Id);
            Assert.Equal(CloudflareState.Running, build.State);
            Assert.Equal("dev", build.Branch);
            Assert.Equal("Fix the header", CloudflareFeed.Short(build.Message, 60));
        }

        [Theory]
        [InlineData("success", "Success")]
        [InlineData("fail", "Failed")]
        [InlineData("failure", "Failed")]
        [InlineData("canceled", "Canceled")]
        public void AWorkersOutcomeBecomesAState(string outcome, string expected)
        {
            string json = "{\"result\":[{\"build_uuid\":\"x\",\"status\":\"stopped\",\"build_outcome\":\"" + outcome + "\",\"created_on\":\"2026-12-06T10:00:00Z\"}]}";
            Assert.Equal(expected, CloudflareFeed.ParseWorkers(json).State.ToString());
        }

        [Fact]
        public void ThePagesDeploymentIsRead()
        {
            CloudflareBuild build = CloudflareFeed.ParsePages(Pages);
            Assert.Equal("a", build.Id);
            Assert.Equal(CloudflareState.Success, build.State);
            Assert.Equal("main", build.Branch);
        }

        [Fact]
        public void APagesStageDecidesTheState()
        {
            string Json(string name, string status) { return "{\"result\":[{\"id\":\"x\",\"created_on\":\"2026-12-06T10:00:00Z\",\"latest_stage\":{\"name\":\"" + name + "\",\"status\":\"" + status + "\"}}]}"; }
            Assert.Equal(CloudflareState.Running, CloudflareFeed.ParsePages(Json("build", "active")).State);
            Assert.Equal(CloudflareState.Running, CloudflareFeed.ParsePages(Json("build", "success")).State); // Only deploy ends it
            Assert.Equal(CloudflareState.Failed, CloudflareFeed.ParsePages(Json("build", "failure")).State);
            Assert.Equal(CloudflareState.Canceled, CloudflareFeed.ParsePages(Json("deploy", "canceled")).State);
        }

        [Fact]
        public void WrongAnswersGiveNothing()
        {
            Assert.Null(CloudflareFeed.ParseWorkers(""));
            Assert.Null(CloudflareFeed.ParseWorkers("not json"));
            Assert.Null(CloudflareFeed.ParsePages("{\"result\":{}}"));
            Assert.Null(CloudflareFeed.ParsePages("{\"result\":[]}"));
        }

        [Fact]
        public void TheWorkerTagIsFoundByName()
        {
            string json = "{\"result\":[{\"id\":\"other\",\"tag\":\"1\"},{\"id\":\"my-site\",\"tag\":\"abc123\"}]}";
            Assert.Equal("abc123", CloudflareFeed.ParseWorkerTag(json, "my-site"));
            Assert.Equal("abc123", CloudflareFeed.ParseWorkerTag(json, "MY-SITE"));
            Assert.Equal("", CloudflareFeed.ParseWorkerTag(json, "nope"));
        }

        [Fact]
        public void OnlyPlainIdsAndNamesGoIntoTheUrl()
        {
            Assert.True(CloudflareFeed.ValidAccount("0123456789abcdef0123456789ABCDEF"));
            Assert.False(CloudflareFeed.ValidAccount("short"));
            Assert.False(CloudflareFeed.ValidAccount("0123456789abcdef0123456789abcde/"));
            Assert.True(CloudflareFeed.ValidName("my-site.v2"));
            Assert.False(CloudflareFeed.ValidName("../x"));
            Assert.False(CloudflareFeed.ValidName("a/b"));
            Assert.False(CloudflareFeed.ValidName(""));
            Assert.True(CloudflareFeed.ValidToken(new string('a', 40)));
            Assert.False(CloudflareFeed.ValidToken("has space in it 12345678"));
            Assert.False(CloudflareFeed.ValidToken("short"));
        }

        [Fact]
        public void TheFirstLookAnnouncesNothing()
        {
            CloudflareTracker tracker = new CloudflareTracker();
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("1", CloudflareState.Running)));
            Assert.Equal(CloudflareEvent.Done, tracker.Next(Build("1", CloudflareState.Success)));
        }

        [Fact]
        public void ABuildIsAnnouncedWhenItStartsAndWhenItEnds()
        {
            CloudflareTracker tracker = new CloudflareTracker();
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("1", CloudflareState.Success)));
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("1", CloudflareState.Success)));
            Assert.Equal(CloudflareEvent.Started, tracker.Next(Build("2", CloudflareState.Running)));
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("2", CloudflareState.Running)));
            Assert.Equal(CloudflareEvent.Failed, tracker.Next(Build("2", CloudflareState.Failed)));
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("2", CloudflareState.Failed)));
        }

        [Fact]
        public void ABuildOverBeforeTheNextLookIsStillAnnounced()
        {
            CloudflareTracker tracker = new CloudflareTracker();
            tracker.Next(Build("1", CloudflareState.Success));
            Assert.Equal(CloudflareEvent.Done, tracker.Next(Build("2", CloudflareState.Success)));
            Assert.Equal(CloudflareEvent.Failed, tracker.Next(Build("3", CloudflareState.Failed)));
        }

        [Fact]
        public void ACanceledBuildSaysNothing()
        {
            CloudflareTracker tracker = new CloudflareTracker();
            tracker.Next(Build("1", CloudflareState.Success));
            Assert.Equal(CloudflareEvent.Started, tracker.Next(Build("2", CloudflareState.Running)));
            Assert.Equal(CloudflareEvent.None, tracker.Next(Build("2", CloudflareState.Canceled)));
        }
    }
}
