using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Login
{
    [TestFixture]
    public class TC_LOGIN_005 : BaseTest
    {
        // Verify that a logged-in user can successfully log out
        [Test]
        public void VerifyLogout()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Verify that the products page is displayed after login
            Assert.That(ProductsPage.GetPageTitle(), Is.EqualTo("Products"),
                "Login was unsuccessful. The products page was not displayed.");

            // Open the navigation menu
            NavigationPage.OpenMenu();

            // Click the logout option
            NavigationPage.Logout();

            // Verify that the login page is displayed after logout
            Assert.That(LoginPage.IsLoginPageDisplayed(), Is.True,
                "The login page was not displayed after logout.");
        }
    }
}
