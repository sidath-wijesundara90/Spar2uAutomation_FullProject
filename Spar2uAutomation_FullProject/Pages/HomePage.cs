
using OpenQA.Selenium;

namespace Spar2uAutomation.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IWebDriver driver) : base(driver) { }

        private IWebElement SearchBox => driver.FindElement(By.Name("q"));
        private IWebElement SearchBtn => driver.FindElement(By.CssSelector("button[type='submit']"));

        public void SearchProduct(string product)
        {
            SearchBox.Clear();
            SearchBox.SendKeys(product);
            SearchBtn.Click();
        }
    }
}
