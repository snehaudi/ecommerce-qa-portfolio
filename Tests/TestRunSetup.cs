
using NUnit.Framework;
using ECommerceAutomation.Utilities;

namespace ECommerceAutomation.Tests
{
    [SetUpFixture]
    public class TestRunSetup
    {
        [OneTimeSetUp]
        public void BeforeTestRun()
        {
            ExtentReportManager.InitializeReport();
        }

        [OneTimeTearDown]
        public void AfterTestRun()
        {
            ExtentReportManager.FlushReport();
        }
    }
}
