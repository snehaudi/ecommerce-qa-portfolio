
using ECommerceAutomation.Pages;
using ECommerceAutomation.Tests;
using NUnit.Framework;

namespace ECommerceAutomation.Tests.Checkout
{
    public class TC_CHK_003 : BaseTest
    {
        [Test]
        public void ContinueWithValidCheckoutInformation()
        {
            // Step 1: Read valid login credentials
            string username = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Username");

            string password = DataReader.GetTestData(
                "LoginTestData", "ValidLogin", "Password");

            // Step 2: Login to the application
            LoginPage.Login(username, password);

            // Step 3: Verify products page
            Assert.That(
                ProductsPage.GetProductCount(),
                Is.GreaterThan(0),
                "Products page was not displayed.");

            // Step 4: Select one product
            string productName = ProductsPage.GetProductNames()[0];

            // Step 5: Add product to cart
            ProductsPage.AddProductToCart(productName);

            // Step 6: Open cart
            ProductsPage.OpenCart();

            // Step 7: Verify product is in cart
            Assert.That(
                CartPage.IsProductInCart(productName),
                Is.True,
                "Selected product was not added to the cart.");

            // Step 8: Proceed to checkout
            CartPage.ProceedToCheckout();

            // Step 9: Verify checkout information page
            Assert.That(
                CheckoutPage.IsCheckoutInformationPageDisplayed(),
                Is.True,
                "Checkout information page was not displayed.");

            // Step 10: Read valid checkout information
            string firstName = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "FirstName");

            string lastName = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "LastName");

            string postalCode = DataReader.GetTestData(
                "CheckoutTestData", "ValidInformation", "PostalCode");

            // Step 11: Verify test data
            Assert.That(firstName, Is.Not.Empty,
                "First name test data is empty.");

            Assert.That(lastName, Is.Not.Empty,
                "Last name test data is empty.");

            Assert.That(postalCode, Is.Not.Empty,
                "Postal code test data is empty.");

            // Step 12: Enter checkout information
            CheckoutPage.EnterCheckoutInformation(
                firstName,
                lastName,
                postalCode);

            // Step 13: Verify entered information
            Assert.That(
                CheckoutPage.GetFirstNameValue(),
                Is.EqualTo(firstName));

            Assert.That(
                CheckoutPage.GetLastNameValue(),
                Is.EqualTo(lastName));

            Assert.That(
                CheckoutPage.GetPostalCodeValue(),
                Is.EqualTo(postalCode));

            // Step 14: Click Continue
            CheckoutPage.Continue();

            // Step 15: Verify navigation to Order Overview
            Assert.That(
                Driver.Url,
                Does.Contain("checkout-step-two.html"),
                "Checkout navigation failed. " +
                "Current URL: " + Driver.Url);

            // Step 16: Verify Order Overview page title
            Assert.That(
                OrderOverviewPage.GetPageTitle(),
                Is.EqualTo("Checkout: Overview"),
                "The order overview page was not displayed.");
        }
    }
}
