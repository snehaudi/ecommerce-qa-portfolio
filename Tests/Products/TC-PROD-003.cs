using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using System.Globalization;
using ECommerceAutomation.Tests;
using ECommerceAutomation.Pages;

namespace ECommerceAutomation.Tests.Products
{
    [TestFixture]
    public class TC_PROD_003 : BaseTest
    {
        [Test]
        public void VerifyProductSorting()
        {
            // Retrieve valid login credentials from the JSON file
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Log in using valid credentials
            LoginPage.Login(username, password);

            // Verify products are available before sorting
            Assert.That(ProductsPage.GetProductCount(), Is.GreaterThan(0));

            // Verify sorting by product name in ascending order
            ProductsPage.SelectSortOption("az");

            var actualNamesAZ = ProductsPage.GetProductNames();

            var expectedNamesAZ = actualNamesAZ
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Assert.That(actualNamesAZ, Is.EqualTo(expectedNamesAZ),
                "Products are not sorted from A to Z.");

            // Verify sorting by product name in descending order
            ProductsPage.SelectSortOption("za");

            var actualNamesZA = ProductsPage.GetProductNames();

            var expectedNamesZA = actualNamesZA
                .OrderByDescending(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Assert.That(actualNamesZA, Is.EqualTo(expectedNamesZA),
                "Products are not sorted from Z to A.");

            // Verify sorting by price in ascending order
            ProductsPage.SelectSortOption("lohi");

            var actualPricesLowToHigh = ProductsPage.GetProductPrices()
                .Select(price => decimal.Parse(
                    price.Replace("$", ""),
                    CultureInfo.InvariantCulture))
                .ToList();

            var expectedPricesLowToHigh = actualPricesLowToHigh
                .OrderBy(price => price)
                .ToList();

            Assert.That(actualPricesLowToHigh,
                Is.EqualTo(expectedPricesLowToHigh),
                "Products are not sorted by price from low to high.");

            // Verify sorting by price in descending order
            ProductsPage.SelectSortOption("hilo");

            var actualPricesHighToLow = ProductsPage.GetProductPrices()
                .Select(price => decimal.Parse(
                    price.Replace("$", ""),
                    CultureInfo.InvariantCulture))
                .ToList();

            var expectedPricesHighToLow = actualPricesHighToLow
                .OrderByDescending(price => price)
                .ToList();

            Assert.That(actualPricesHighToLow,
                Is.EqualTo(expectedPricesHighToLow),
                "Products are not sorted by price from high to low.");
        }
    }
}
