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
    public class TC_CART_003 : BaseTest
    {
        [Test]
        public void RemoveProductFromCart()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Select one available product
            string selectedProduct = ProductsPage.GetProductNames().First();

            // Add the selected product to the cart
            ProductsPage.AddProductToCart(selectedProduct);

            // Open the shopping cart
            ProductsPage.OpenCart();

            // Verify that the product is initially in the cart
            Assert.That(CartPage.IsProductInCart(selectedProduct), Is.True,
                "The selected product was not found in the cart.");

            // Remove the selected product from the cart
            CartPage.RemoveProduct(selectedProduct);

            // Verify that the selected product is removed
            Assert.That(CartPage.IsProductInCart(selectedProduct), Is.False,
                "The selected product was not removed from the cart.");

            // Verify that the cart is empty
            Assert.That(CartPage.GetCartItemCount(), Is.EqualTo(0),
                "The cart is not empty after removing the product.");

            // Verify that the cart indicator is no longer displayed
            Assert.That(CartPage.IsCartBadgeDisplayed(), Is.False,
                "The cart indicator is still displayed after removing the product.");
        }
    }
}
