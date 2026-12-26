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
    public class TC_CART_001 : BaseTest
    {
        [Test]
        public void AddOneProductToCart()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Select one available product
            string selectedProduct =
                ProductsPage.GetProductNames().First();

            // Add the selected product to the cart
            ProductsPage.AddProductToCart(selectedProduct);

            // Verify that the cart badge is updated
            Assert.That(ProductsPage.GetCartBadgeCount(), Is.EqualTo("1"),
                "The cart indicator was not updated.");

            // Open the shopping cart
            ProductsPage.OpenCart();

            // Verify that the selected product appears in the cart
            Assert.That(CartPage.IsProductInCart(selectedProduct), Is.True,
                "The selected product was not added to the cart.");

            // Verify that the cart contains one product
            Assert.That(CartPage.GetCartItemCount(), Is.EqualTo(1),
                "The cart does not contain exactly one product.");
        }
    }
}
