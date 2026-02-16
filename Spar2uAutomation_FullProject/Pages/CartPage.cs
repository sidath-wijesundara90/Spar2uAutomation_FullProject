
using OpenQA.Selenium;

namespace Spar2uAutomation.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IWebDriver driver) : base(driver) { }

        private IWebElement CheckoutBtn => driver.FindElement(By.XPath("//button[contains(text(),'Checkout')]"));

        public void ProceedToCheckout()
        {
            CheckoutBtn.Click();
        }
    }
}
