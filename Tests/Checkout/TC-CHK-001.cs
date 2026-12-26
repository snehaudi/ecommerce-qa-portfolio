
using ECommerceAutomation.Pages;
using ECommerceAutomation.Tests;
using NUnit.Framework;

namespace ECommerceAutomation.Tests.Checkout
{
    public class TC_CHK_001 : BaseTest
    {
        [Test]
        public void ProceedToCheckout()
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

            // Step 5: Add selected product to cart
            ProductsPage.AddProductToCart(productName);

            // Step 6: Verify product was added
            Assert.That(
                ProductsPage.IsProductAddedToCart(productName),
                Is.True,
                "Selected product was not added to the cart.");

            // Step 7: Verify cart badge count
            Assert.That(
                ProductsPage.GetCartBadgeCount(),
                Is.EqualTo("1"),
                "Cart badge count was not updated correctly.");

            // Step 8: Open shopping cart
            ProductsPage.OpenCart();

            CartPage.DebugCartPage();

            // Step 9: Verify cart contains one product
            Assert.That(
                CartPage.GetCartItemCount(),
                Is.EqualTo(1),
                "The cart does not contain one product.");

            // Step 10: Verify selected product is in cart
            Assert.That(
                CartPage.IsProductInCart(productName),
                Is.True,
                "Selected product was not found in the cart.");

            // Step 11: Proceed to checkout
            CartPage.ProceedToCheckout();

            // Step 12: Verify checkout information page
            Assert.That(
                CheckoutPage.IsCheckoutInformationPageDisplayed(),
                Is.True,
                "Checkout information page was not displayed.");

            // Step 13: Verify checkout page title
            Assert.That(
                CheckoutPage.GetPageTitle(),
                Is.EqualTo("Checkout: Your Information"),
                "Incorrect checkout page title.");
        }
    }
}
