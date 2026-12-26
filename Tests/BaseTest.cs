using ECommerceAutomation.Drivers;
using ECommerceAutomation.Utilities;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Pages 
{
    public class BaseTest
    {

        // Store the browser driver instance
        protected IWebDriver Driver;
        // Store the JSON test data reader instance
        protected JsonDataReader DataReader;
        // Store the LoginPage object
        protected LoginPage LoginPage;
        // Store the ProductsPage object
        protected ProductsPage ProductsPage;
        // Store the ProductDetailsPage object
        protected ProductDetailsPage ProductDetailsPage;
        // Store the CartPage object
        protected CartPage CartPage;
        // Store the CheckoutPage object
        protected CheckoutPage CheckoutPage;
        // Store the CheckoutOverviewPage object
        protected OrderOverviewPage OrderOverviewPage;
        // Store the OrderCompletePage object
        protected OrderCompletePage OrderCompletePage;
        // Store the NavigationPage object
        protected NavigationPage NavigationPage;

        // Initialize the browser and test dependencies before each test

        [SetUp]
        public void SetUp()
        {
            ExtentReportManager.CreateTest(
            TestContext.CurrentContext.Test.Name
             );

            // Initialize the JSON test data reader
            DataReader = new JsonDataReader();

            // Retrieve the application URL from the JSON file
            string baseUrl = DataReader.GetTestData(
                "ApplicationSettings",
                "",
                "BaseUrl"
            );

            // Validate the application URL
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? applicationUri) ||
                (applicationUri.Scheme != Uri.UriSchemeHttp &&
                 applicationUri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException(
                    $"Invalid application URL: {baseUrl}");
            }

            // Create a new Chrome browser instance
            Driver = DriverFactory.CreateDriver();

            // Navigate to the application URL
            Driver.Navigate().GoToUrl(applicationUri);

            // Initialize page objects
            LoginPage = new LoginPage(Driver);
            ProductsPage = new ProductsPage(Driver);
            ProductDetailsPage = new ProductDetailsPage(Driver);
            CartPage = new CartPage(Driver);
            CheckoutPage = new CheckoutPage(Driver);
            OrderOverviewPage = new OrderOverviewPage(Driver);
            OrderCompletePage = new OrderCompletePage(Driver);
            NavigationPage = new NavigationPage(Driver);
        }


        // Close the browser and release resources after each test
        [TearDown]
        public void TearDown()
        {
            // Capture the test execution result
            var result = TestContext.CurrentContext.Result;

            // Log the test execution result
            switch (result.Outcome.Status)
            {
                case NUnit.Framework.Interfaces.TestStatus.Passed:
                    ExtentReportManager.LogPass("Test passed successfully.");
                    break;

                case NUnit.Framework.Interfaces.TestStatus.Failed:
                    ExtentReportManager.LogFail(
                        result.Message ?? "Test failed.");
                    break;

                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                    ExtentReportManager.LogSkip(
                        result.Message ?? "Test was skipped.");
                    break;
            }

            // Close the browser if the driver instance exists
            Driver?.Quit();
            // Release the browser driver resources
            Driver?.Dispose();
        }
    }
}