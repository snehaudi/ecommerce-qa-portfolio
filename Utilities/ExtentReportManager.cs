
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace ECommerceAutomation.Utilities
{
    public static class ExtentReportManager
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;

        private static readonly object LockObject = new object();

        public static void InitializeReport()
        {
            string reportDirectory = Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..", "..", "..",
                    "TestResults"
                )
            );

            Directory.CreateDirectory(reportDirectory);

            string reportPath = Path.Combine(
                reportDirectory,
                "ExtentReport.html"
            );

            var sparkReporter = new ExtentSparkReporter(reportPath);

            _extent = new ExtentReports();
            _extent.AttachReporter(sparkReporter);
        }

        public static void CreateTest(string testName)
        {
            lock (LockObject)
            {
                _test = _extent.CreateTest(testName);
            }
        }

        public static void LogPass(string message)
        {
            _test?.Pass(message);
        }

        public static void LogFail(string message)
        {
            _test?.Fail(message);
        }

        public static void LogSkip(string message)
        {
            _test?.Skip(message);
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }
    }
}
