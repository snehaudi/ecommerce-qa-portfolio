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
    public class TC_PROD_002 : BaseTest
    {
        [Test]
        public void VerifyProductDetails()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Retrieve the first product name from the products page
            string selectedProductName =
                ProductsPage.GetProductNames().First();

            // Select the product
            ProductsPage.SelectProduct(selectedProductName);

            // Verify that the selected product name matches the details page
            Assert.That(ProductDetailsPage.GetProductName(),
                Is.EqualTo(selectedProductName),
                "The product name does not match.");

            // Verify that the product price is displayed
            Assert.That(ProductDetailsPage.GetProductPrice(),
                Is.Not.Empty, "The product price is not displayed.");

            // Verify that the product image is displayed
            Assert.That(ProductDetailsPage.IsProductImageDisplayed(),
                Is.True, "The product image is not displayed.");
        }
    }
}
