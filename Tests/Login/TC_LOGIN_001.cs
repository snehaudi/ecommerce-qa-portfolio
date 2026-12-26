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
    public class TC_LOGIN_001 : BaseTest
    {
        // Verify that a user can log in with valid credentials
        [Test]
        public void VerifySuccessfulLogin()
        {
            // Retrieve valid login test data from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            string expectedResult = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "ExpectedResult");

            // Enter valid credentials and click the login button
            LoginPage.Login(username, password);

            // Retrieve the actual products page title
            string actualResult = ProductsPage.GetPageTitle();

            // Verify that the user is successfully redirected to the products page
            Assert.That(actualResult, Is.EqualTo(expectedResult),
                "The user was not redirected to the Products page.");
        }
    }
}