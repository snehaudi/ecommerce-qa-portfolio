using ECommerceAutomation.Pages;
using ECommerceAutomation.Tests;
using NUnit.Framework;
using System.Collections.Generic;

namespace ECommerceAutomation.Tests.Cart
{
    public class TC_CART_004 : BaseTest
    {
        [Test]
        public void VerifyCartPersistenceDuringNavigation()
        {
            // Step 1: Login with valid credentials
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            LoginPage.Login(username, password);

            // Step 2: Get all available product names
            List<string> productNames = ProductsPage.GetProductNames();

            Assert.That(productNames, Is.Not.Empty,
                "No products are displayed on the Products page.");

            // Step 3: Add all products to the cart
            foreach (string productName in productNames)
            {
                ProductsPage.AddProductToCart(productName);
            }

            // Step 4: Open the cart
            ProductsPage.OpenCart();

            // Step 5: Capture initial cart contents
            List<string> initialCartProducts =
                CartPage.GetCartProductNames();

            Assert.That(initialCartProducts.Count,
                Is.EqualTo(productNames.Count),
                "Not all products were added to the cart.");

            // Step 6: Navigate back to the Products page
            CartPage.ContinueShopping();

            // Step 7: Open the cart again
            ProductsPage.OpenCart();

            // Step 8: Capture cart contents after navigation
            List<string> actualCartProducts =
                CartPage.GetCartProductNames();

            // Step 9: Verify cart contents are maintained
            Assert.That(
                actualCartProducts,
                Is.EquivalentTo(initialCartProducts),
                "The cart contents changed during navigation.");
        }
    }
}