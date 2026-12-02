namespace test.Reporting
{
    public class ScenarioResult
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ScreenshotRelativePath { get; set; } = string.Empty;
        public DateTime ExecutedAt { get; set; } = DateTime.Now;
    }
}
