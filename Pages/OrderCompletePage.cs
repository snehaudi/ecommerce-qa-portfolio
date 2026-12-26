using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ECommerceAutomation.Pages
{
    public class OrderCompletePage : BasePage
    {
        private readonly By PageTitle = By.ClassName("title");
        private readonly By ConfirmationMessage = By.ClassName("complete-header");
        private readonly By ConfirmationText = By.ClassName("complete-text");

        public OrderCompletePage(IWebDriver driver) : base(driver)
        {
        }

        public string GetPageTitle()
        {
            return GetText(PageTitle);
        }

        public string GetConfirmationMessage()
        {
            return GetText(ConfirmationMessage);
        }

        public string GetConfirmationText()
        {
            return GetText(ConfirmationText);
        }

        public bool IsOrderCompleted()
        {
            return IsElementDisplayed(ConfirmationMessage);
        }
    }
}
