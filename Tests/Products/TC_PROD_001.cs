using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Products
{
    [TestFixture]
    public class TC_PROD_001 : BaseTest
    {
        [Test]
        public void VerifyProductsAreDisplayed()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Verify that the products page is displayed
            Assert.That(ProductsPage.GetPageTitle(), Is.EqualTo("Products"));

            // Verify that products are displayed
            Assert.That(ProductsPage.AreAllProductsDisplayed(), Is.True,
                "Products are not displayed.");

            // Verify that product names are available
            Assert.That(ProductsPage.GetProductNames(),
                Is.Not.Empty, "Product names are not displayed.");

            // Verify that product prices are displayed
            Assert.That(ProductsPage.AreProductPricesDisplayed(), Is.True,
                "Product prices are not displayed.");

            // Verify that Add to Cart buttons are displayed
            Assert.That(ProductsPage.AreAddToCartButtonsDisplayed(), Is.True,
                "Add to Cart buttons are not displayed.");
        }
    }
}
