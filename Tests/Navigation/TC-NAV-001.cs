using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Navigation
{
    [TestFixture]
    public class TC_NAV_001 : BaseTest
    {
        [Test]
        public void VerifyNavigationMenu()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Open the navigation menu
            NavigationPage.OpenMenu();

            // Verify that the navigation menu is displayed
            Assert.That(NavigationPage.IsMenuDisplayed(), Is.True,
                "The navigation menu was not displayed.");

            // Verify that all expected menu options are displayed
            Assert.That(NavigationPage.AreMenuOptionsDisplayed(), Is.True,
                "One or more navigation menu options were not displayed.");
        }
    }
}
