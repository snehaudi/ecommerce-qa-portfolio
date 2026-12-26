using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ECommerceAutomation.Pages
{
    public class ProductDetailsPage : BasePage
    {
        private readonly By ProductName = By.ClassName("inventory_details_name");
        private readonly By ProductPrice = By.ClassName("inventory_details_price");
        private readonly By ProductImage = By.ClassName("inventory_details_img");

        public ProductDetailsPage(IWebDriver driver) : base(driver)
        {
        }

        public string GetProductName()
        {
            return GetText(ProductName);
        }

        public string GetProductPrice()
        {
            return GetText(ProductPrice);
        }

        public bool IsProductImageDisplayed()
        {
            return IsElementDisplayed(ProductImage);
        }
    }
}
