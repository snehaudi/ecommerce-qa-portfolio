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
    public class TC_LOGIN_003 : BaseTest
    {
        // Verify that login is rejected when an invalid password is entered
        [Test]
        public void VerifyLoginWithInvalidPassword()
        {
            // Retrieve invalid password test data from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "InvalidPassword", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "InvalidPassword", "Password");

            string expectedMessage = DataReader.GetTestData(
                "LoginTestData", "InvalidPassword", "ExpectedErrorMessage");

            // Enter the valid username and invalid password
            LoginPage.Login(username, password);

            // Retrieve the actual login error message
            string actualMessage = LoginPage.GetErrorMessage();

            // Verify that the expected error message is displayed
            Assert.That(
                actualMessage,
                Does.Contain(expectedMessage),
                "The expected login error message was not displayed.");
        }
    }
}
