using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Checkout
{
    [TestFixture]
    public class TC_CHK_002 : BaseTest
    {
        [Test]
        public void ValidateRequiredCheckoutFields()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Retrieve empty checkout test data from the JSON file
            string firstName = DataReader.GetTestData(
                "CheckoutTestData", "EmptyFields", "FirstName");

            string lastName = DataReader.GetTestData(
                "CheckoutTestData", "EmptyFields", "LastName");

            string postalCode = DataReader.GetTestData(
                "CheckoutTestData", "EmptyFields", "PostalCode");

            string expectedMessage = DataReader.GetTestData(
                "CheckoutTestData", "EmptyFields", "ExpectedErrorMessage");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Add one product to the cart
            string selectedProduct = ProductsPage.GetProductNames().First();
            ProductsPage.AddProductToCart(selectedProduct);

            // Open the shopping cart
            ProductsPage.OpenCart();

            // Proceed to checkout
            CartPage.ProceedToCheckout();

            // Leave all required checkout fields empty
            CheckoutPage.EnterCheckoutInformation(
                firstName, lastName, postalCode);

            // Select Continue
            CheckoutPage.Continue();

            // Retrieve the actual validation message
            string actualMessage = CheckoutPage.GetErrorMessage();

            // Verify that the required-field validation is displayed
            Assert.That(actualMessage, Does.Contain(expectedMessage),
                "The expected checkout validation message was not displayed.");

            // Verify that the user remains on the checkout information page
            Assert.That(
                CheckoutPage.IsCheckoutInformationPageDisplayed(),
                Is.True,
                "The application continued without the required information.");
        }
    }
}
