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
    public class TC_LOGIN_004 : BaseTest
    {
        // Verify that login is prevented when both fields are empty
        [Test]
        public void VerifyEmptyLoginFields()
        {
            // Retrieve empty field test data from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "EmptyUsernameAndPassword", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "EmptyUsernameAndPassword", "Password");

            string expectedMessage = DataReader.GetTestData(
                "LoginTestData", "EmptyUsernameAndPassword", "ExpectedErrorMessage");

            // Click the login button without entering credentials
            LoginPage.Login(username, password);

            // Retrieve the actual validation message
            string actualMessage = LoginPage.GetErrorMessage();

            // Verify that the required-field validation message is displayed
            Assert.That(
                actualMessage,
                Does.Contain(expectedMessage),
                "The expected required-field validation message was not displayed.");
        }
    }
}
