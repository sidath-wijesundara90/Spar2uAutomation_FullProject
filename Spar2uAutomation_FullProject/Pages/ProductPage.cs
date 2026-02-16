
using OpenQA.Selenium;

namespace Spar2uAutomation.Pages
{
    public class ProductPage : BasePage
    {
        public ProductPage(IWebDriver driver) : base(driver) { }

        private IWebElement FirstProduct => driver.FindElement(By.CssSelector(".product-item"));
        private IWebElement AddToCartBtn => driver.FindElement(By.XPath("//button[contains(text(),'Add to cart')]"));
        private IWebElement CartIcon => driver.FindElement(By.CssSelector(".cart-icon"));

        public void AddFirstProductToCart()
        {
            FirstProduct.Click();
            AddToCartBtn.Click();
        }

        public void GoToCart()
        {
            CartIcon.Click();
        }
    }
}
