
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace ECommerceAutomation.Drivers
{
    public class DriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            ChromeOptions options = new ChromeOptions();

            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");

            return new ChromeDriver(options);
        }
    }
}
