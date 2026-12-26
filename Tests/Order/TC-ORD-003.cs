using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Order
{
    [TestFixture]
    public class TC_ORD_003 : BaseTest
    {
        [Test]
        public void CompleteTheOrder()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Retrieve valid checkout information from the JSON file
            string firstName = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "FirstName");

            string lastName = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "LastName");

            string postalCode = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "PostalCode");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Select one available product
            string selectedProduct = ProductsPage.GetProductNames().First();

            // Add the selected product to the cart
            ProductsPage.AddProductToCart(selectedProduct);

            // Open the shopping cart
            ProductsPage.OpenCart();

            // Proceed to checkout
            CartPage.ProceedToCheckout();

            // Enter valid checkout information
            CheckoutPage.EnterCheckoutInformation(
                firstName, lastName, postalCode);

            // Continue to the order overview page
            CheckoutPage.Continue();

            // Verify that the order overview page is displayed
            Assert.That(
                OrderOverviewPage.GetPageTitle(),
                Is.EqualTo("Checkout: Overview"));

            // Finish the order
            OrderOverviewPage.FinishOrder();

            // Verify that the order completion page is displayed
            Assert.That(
                OrderCompletePage.GetPageTitle(),
                Is.EqualTo("Checkout: Complete!"),
                "The order completion page was not displayed.");

            // Verify that the order confirmation message is displayed
            Assert.That(
                OrderCompletePage.IsOrderCompleted(),
                Is.True,
                "The order confirmation message was not displayed.");

            Assert.That(
                OrderCompletePage.GetConfirmationMessage(),
                Is.EqualTo("Thank you for your order!"),
                "The expected order confirmation message was not displayed.");
        }
    }
}
