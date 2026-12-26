
using OpenQA.Selenium;

namespace ECommerceAutomation.Pages
{
    public class CheckoutPage : BasePage
    {
        private readonly By FirstNameField = By.Id("first-name");
        private readonly By LastNameField = By.Id("last-name");
        private readonly By PostalCodeField = By.Id("postal-code");
        private readonly By ContinueButton = By.Id("continue");
        private readonly By ErrorMessage = By.CssSelector("[data-test='error']");
        private readonly By PageTitle = By.ClassName("title");

        public CheckoutPage(IWebDriver driver) : base(driver)
        {
        }

        public void EnterCheckoutInformation(
            string firstName,
            string lastName,
            string postalCode)
        {
            EnterText(FirstNameField, firstName);
            EnterText(LastNameField, lastName);
            EnterText(PostalCodeField, postalCode);
        }

        public void Continue()
        {
            Click(ContinueButton);

            Wait.Until(driver =>
            {
                bool overviewPageDisplayed =
                    driver.Url.Contains("checkout-step-two.html");

                bool validationErrorDisplayed =
                    driver.FindElements(ErrorMessage)
                        .Any(element => element.Displayed);

                return overviewPageDisplayed || validationErrorDisplayed;
            });
        }

        public string GetFirstNameValue()
        {
            return Find(FirstNameField).GetAttribute("value") ?? "";
        }

        public string GetLastNameValue()
        {
            return Find(LastNameField).GetAttribute("value") ?? "";
        }

        public string GetPostalCodeValue()
        {
            return Find(PostalCodeField).GetAttribute("value") ?? "";
        }

        public bool IsErrorMessageDisplayed()
        {
            return Driver.FindElements(ErrorMessage)
                .Any(element => element.Displayed);
        }

        public string GetErrorMessage()
        {
            return GetText(ErrorMessage);
        }

        public string GetPageTitle()
        {
            return GetText(PageTitle);
        }

        public bool IsCheckoutInformationPageDisplayed()
        {
            return Driver.Url.Contains("checkout-step-one.html");
        }
    }
}
