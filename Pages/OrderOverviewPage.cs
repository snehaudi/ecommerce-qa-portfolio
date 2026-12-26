
using OpenQA.Selenium;
using System.Globalization;

namespace ECommerceAutomation.Pages
{
    public class OrderOverviewPage : BasePage
    {
        private readonly By PageTitle = By.ClassName("title");
        private readonly By OverviewItems = By.ClassName("cart_item");
        private readonly By ItemNames = By.ClassName("inventory_item_name");
        private readonly By ItemPrices = By.ClassName("inventory_item_price");

        private readonly By Subtotal =
            By.ClassName("summary_subtotal_label");

        private readonly By Tax =
            By.ClassName("summary_tax_label");

        private readonly By Total =
            By.ClassName("summary_total_label");

        private readonly By FinishButton = By.Id("finish");

        public OrderOverviewPage(IWebDriver driver) : base(driver)
        {
        }

        public string GetPageTitle()
        {
            Wait.Until(driver =>
                driver.Url.Contains("checkout-step-two.html"));

            return GetText(PageTitle);
        }

        public int GetOverviewItemCount()
        {
            return Driver.FindElements(OverviewItems).Count;
        }

        public List<string> GetOverviewItemNames()
        {
            return Driver.FindElements(ItemNames)
                .Select(item => item.Text)
                .ToList();
        }

        public List<decimal> GetOverviewItemPrices()
        {
            return Driver.FindElements(ItemPrices)
                .Select(item => ParsePrice(item.Text))
                .ToList();
        }

        public decimal GetSubtotal()
        {
            return ParsePrice(GetText(Subtotal));
        }

        public decimal GetTax()
        {
            return ParsePrice(GetText(Tax));
        }

        public decimal GetTotal()
        {
            return ParsePrice(GetText(Total));
        }

        public void FinishOrder()
        {
            Click(FinishButton);
        }

        public decimal ParsePrice(string priceText)
        {
            string numericValue = new string(
                priceText
                    .Where(character =>
                        char.IsDigit(character) ||
                        character == '.')
                    .ToArray());

            return decimal.Parse(
                numericValue,
                CultureInfo.InvariantCulture);
        }
    }
}
