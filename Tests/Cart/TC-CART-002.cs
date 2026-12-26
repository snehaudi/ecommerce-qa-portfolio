using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Cart
{
    [TestFixture]
    public class TC_CART_002 : BaseTest
    {
        [Test]
        public void AddMultipleProductsToCart()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Retrieve at least two product names
            var availableProducts = ProductsPage.GetProductNames();

            Assert.That(availableProducts.Count, Is.GreaterThanOrEqualTo(2),
                "At least two products are required for this test.");

            var selectedProducts = availableProducts.Take(2).ToList();

            // Add the selected products to the cart
            foreach (string product in selectedProducts)
            {
                ProductsPage.AddProductToCart(product);
            }

            // Verify that the cart indicator reflects the selected quantity
            Assert.That(ProductsPage.GetCartBadgeCount(), Is.EqualTo("2"),
                "The cart indicator does not reflect two products.");

            // Open the shopping cart
            ProductsPage.OpenCart();

            // Verify that all selected products appear in the cart
            var actualCartProducts = CartPage.GetCartProductNames();

            foreach (string product in selectedProducts)
            {
                Assert.That(actualCartProducts, Does.Contain(product),
                    $"The product '{product}' was not found in the cart.");
            }

            // Verify that the cart contains two products
            Assert.That(CartPage.GetCartItemCount(), Is.EqualTo(2),
                "The cart does not contain exactly two products.");
        }
    }
}
