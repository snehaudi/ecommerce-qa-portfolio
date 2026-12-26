
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ECommerceAutomation.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(15));
        }

        protected IWebElement Find(By locator)
        {
            return Wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);

                    return element.Displayed ? element : null!;
                }
                catch (StaleElementReferenceException)
                {
                    return null!;
                }
                catch (NoSuchElementException)
                {
                    return null!;
                }
            });
        }

        protected void Click(By locator)
        {
            Find(locator).Click();
        }

        protected void EnterText(By locator, string text)
        {
            IWebElement element = Find(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            return Find(locator).Text;
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return Find(locator).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}
