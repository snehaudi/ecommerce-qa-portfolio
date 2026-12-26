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
    public class TC_ORD_002 : BaseTest
    {
        [Test]
        public void VerifyOrderPriceSummary()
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

            // Retrieve item prices from the overview page
            var itemPrices = OrderOverviewPage.GetOverviewItemPrices();

            // Calculate the expected subtotal
            decimal expectedSubtotal = itemPrices.Sum();

            // Retrieve the actual subtotal, tax, and total
            decimal actualSubtotal = OrderOverviewPage.GetSubtotal();
            decimal actualTax = OrderOverviewPage.GetTax();
            decimal actualTotal = OrderOverviewPage.GetTotal();

            // Verify that the subtotal matches the sum of item prices
            Assert.That(actualSubtotal, Is.EqualTo(expectedSubtotal),
                "The subtotal does not match the sum of item prices.");

            // Verify that the total matches subtotal plus tax
            Assert.That(
                actualTotal,
                Is.EqualTo(actualSubtotal + actualTax),
                "The total does not match the subtotal plus tax.");

        }
    }
}
