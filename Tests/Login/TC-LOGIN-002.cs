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
    public class TC_LOGIN_002 : BaseTest
    {
        // Verify that login is rejected when an invalid username is entered
        [Test]
        public void VerifyLoginWithInvalidUsername()
        {
            // Retrieve invalid username test data from the JSON file
            string username = DataReader.GetTestData(
            "LoginTestData", "InvalidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "InvalidLogin", "Password");

            string expectedMessage = DataReader.GetTestData(
                "LoginTestData", "InvalidLogin", "ExpectedErrorMessage");

            // Enter the invalid username and valid password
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
