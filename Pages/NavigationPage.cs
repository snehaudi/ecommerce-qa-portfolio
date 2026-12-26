using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ECommerceAutomation.Pages
{
    public class NavigationPage : BasePage
    {
        private readonly By MenuButton = By.Id("react-burger-menu-btn");
        private readonly By MenuContainer = By.ClassName("bm-menu");
        private readonly By AllItemsLink = By.Id("inventory_sidebar_link");
        private readonly By AboutLink = By.Id("about_sidebar_link");
        private readonly By LogoutLink = By.Id("logout_sidebar_link");
        private readonly By ResetAppStateLink = By.Id("reset_sidebar_link");

        public NavigationPage(IWebDriver driver) : base(driver)
        {
        }

        public void OpenMenu()
        {
            Click(MenuButton);
            Find(MenuContainer);
        }

        public bool IsMenuDisplayed()
        {
            return IsElementDisplayed(MenuContainer);
        }

        public bool AreMenuOptionsDisplayed()
        {
            return IsElementDisplayed(AllItemsLink) &&
                   IsElementDisplayed(AboutLink) &&
                   IsElementDisplayed(LogoutLink) &&
                   IsElementDisplayed(ResetAppStateLink);
        }

        public void SelectAllItems()
        {
            Click(AllItemsLink);
        }

        public void SelectAbout()
        {
            Click(AboutLink);
        }

        public void Logout()
        {
            Click(LogoutLink);
        }

        public void ResetAppState()
        {
            Click(ResetAppStateLink);
        }
    }
}
