using OpenQA.Selenium;

namespace ECommerceAutomation.Pages;

public class CartPage : BasePage
{
    private readonly By CartItems = By.ClassName("cart_item");
    private readonly By CartItemNames = By.ClassName("inventory_item_name");
    private readonly By CartBadge = By.ClassName("shopping_cart_badge");
    private readonly By ContinueShoppingButton = By.Id("continue-shopping");
    private readonly By CheckoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    public int GetCartItemCount()
    {
        return Driver.FindElements(
            By.ClassName("cart_item")).Count;
    }



    public List<string> GetCartProductNames()
    {
        return Wait.Until(driver =>
        {
            try
            {
                // Locate the current cart product names
                var productElements = driver.FindElements(CartItemNames);

                // Return the available product names
                return productElements
                    .Select(item => item.Text)
                    .ToList();
            }
            catch (StaleElementReferenceException)
            {
                // Retry when an element becomes stale
                return null;
            }
        });
    }



    public bool IsProductInCart(string productName)
    {
        return GetCartProductNames().Contains(productName);
    }

    public void RemoveProduct(string productName)
    {
        IWebElement cartItem = Driver.FindElements(CartItems)
            .First(item => item.FindElement(CartItemNames).Text == productName);

        cartItem.FindElement(By.TagName("button")).Click();
    }

    public string GetCartBadgeCount()
    {
        return Find(CartBadge).Text;
    }

    public bool IsCartBadgeDisplayed()
    {
        return IsElementDisplayed(CartBadge);
    }

    public void ContinueShopping()
    {
        // Wait until the cart page is displayed
        Wait.Until(driver =>
            driver.FindElements(By.ClassName("cart_list")).Count > 0);

        // Locate and click the Continue Shopping button
        IWebElement button = Wait.Until(driver =>
        {
            var element = driver.FindElements(
                By.Id("continue-shopping")).FirstOrDefault();

            return element != null &&
                   element.Displayed &&
                   element.Enabled
                ? element
                : null;
        });

        button.Click();
    }

    public void ProceedToCheckout()
    {
        IWebElement checkoutButton = Wait.Until(driver =>
        {
            var button = driver.FindElement(CheckoutButton);

            return button.Displayed && button.Enabled
                ? button
                : null;
        });

        checkoutButton.Click();

        Wait.Until(driver =>
            driver.Url.Contains("checkout-step-one.html"));
    }

    public void DebugCartPage()
    {
        Console.WriteLine("Cart URL: " + Driver.Url);

        Console.WriteLine(
            "Cart items: " +
            Driver.FindElements(By.ClassName("cart_item")).Count);

        Console.WriteLine(
            "Inventory items: " +
            Driver.FindElements(By.ClassName("inventory_item")).Count);

        Console.WriteLine(
            "Cart item names: " +
            Driver.FindElements(By.ClassName("inventory_item_name")).Count);

        Console.WriteLine(
            "Cart list: " +
            Driver.FindElements(By.ClassName("cart_list")).Count);

        Console.WriteLine(
            "Cart contents: " +
            Driver.FindElement(By.TagName("body")).Text);
    }
}
