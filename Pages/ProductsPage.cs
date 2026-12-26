
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Linq;

namespace ECommerceAutomation.Pages
{
    public class ProductsPage : BasePage
    {
        private readonly By PageTitle = By.ClassName("title");
        private readonly By ProductItems = By.ClassName("inventory_item");
        private readonly By ProductNames = By.ClassName("inventory_item_name");
        private readonly By ProductPrices = By.ClassName("inventory_item_price");
        private readonly By AddToCartButtons = By.ClassName("btn_inventory");
        private readonly By SortDropdown = By.ClassName("product_sort_container");
        private readonly By CartIcon = By.ClassName("shopping_cart_link");

        public ProductsPage(IWebDriver driver) : base(driver)
        {
        }

        public string GetPageTitle()
        {
            return GetText(PageTitle);
        }

        public int GetProductCount()
        {
            return Driver.FindElements(ProductItems).Count;
        }

        public List<string> GetProductNames()
        {
            return Wait.Until(driver =>
            {
                var products = driver.FindElements(
                    By.ClassName("inventory_item_name"));

                var productNames = products
                    .Where(product => product.Displayed)
                    .Select(product => product.Text)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToList();

                return productNames.Count > 0 ? productNames : null;
            });
        }

        public List<string> GetProductPrices()
        {
            return Driver.FindElements(ProductPrices)
                .Select(product => product.Text)
                .ToList();
        }

        public bool AreAllProductsDisplayed()
        {
            var products = Driver.FindElements(ProductItems);

            return products.Count > 0 &&
                   products.All(product => product.Displayed);
        }

        public bool AreProductPricesDisplayed()
        {
            return Driver.FindElements(ProductPrices)
                .All(price => price.Displayed);
        }

        public bool AreAddToCartButtonsDisplayed()
        {
            return Driver.FindElements(AddToCartButtons)
                .All(button => button.Displayed);
        }

        public void SelectProduct(string productName)
        {
            By productLocator = By.XPath(
                $"//div[@class='inventory_item_name ' and text()='{productName}']"
            );

            Click(productLocator);
        }

        public void SelectSortOption(string sortOption)
        {
            SelectElement dropdown = new SelectElement(
                Find(SortDropdown)
            );

            dropdown.SelectByValue(sortOption);
        }

        public void AddProductToCart(string productName)
        {
            IWebElement product = Wait.Until(driver =>
            {
                try
                {
                    var products = driver.FindElements(ProductItems);

                    return products.FirstOrDefault(item =>
                        item.FindElement(ProductNames).Text.Trim() == productName);
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });

            IWebElement addButton = product.FindElement(
                By.CssSelector("button.btn_inventory"));

            Wait.Until(driver => addButton.Displayed && addButton.Enabled);

            addButton.Click();

            // Verify that the product was added to the cart
            Wait.Until(driver =>
            {
                try
                {
                    var button = product.FindElement(By.TagName("button"));
                    return button.Text.Trim() == "Remove";
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public void OpenCart()
        {
            Click(CartIcon);
        }

        public string GetCartBadgeCount()
        {
            var badges = Driver.FindElements(
                By.ClassName("shopping_cart_badge"));

            return badges.Count > 0 ? badges[0].Text : "0";
        }

        public bool IsProductAddedToCart(string productName)
        {
            IWebElement product = Driver.FindElements(ProductItems)
                .FirstOrDefault(item =>
                    item.FindElement(ProductNames).Text.Trim() == productName);

            if (product == null)
                return false;

            return product.FindElement(By.TagName("button"))
                .Text.Trim() == "Remove";
        }
    }
}
