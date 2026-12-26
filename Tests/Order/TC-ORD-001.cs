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
    public class TC_ORD_001 : BaseTest
    {
        [Test]
        public void VerifyOrderOverviewItems()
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

            // Select at least two products
            var selectedProducts = ProductsPage.GetProductNames()
                .Take(2)
                .ToList();

            Assert.That(selectedProducts.Count, Is.EqualTo(2),
                "At least two products are required for this test.");

            // Add the selected products to the cart
            foreach (string product in selectedProducts)
            {
                ProductsPage.AddProductToCart(product);
            }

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

            // Retrieve the products displayed on the overview page
            var actualProducts =
                OrderOverviewPage.GetOverviewItemNames();

            // Verify that all selected products appear in the overview
            foreach (string product in selectedProducts)
            {
                Assert.That(actualProducts, Does.Contain(product),
                    $"Product '{product}' was not displayed in the order overview.");
            }

            // Verify that the overview contains two products
            Assert.That(
                OrderOverviewPage.GetOverviewItemCount(),
                Is.EqualTo(2),
                "The order overview does not contain two products.");
        }
    }
}