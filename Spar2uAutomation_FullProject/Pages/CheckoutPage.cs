
using OpenQA.Selenium;

namespace Spar2uAutomation.Pages
{
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IWebDriver driver) : base(driver) { }

        public void FillGuestDetails()
        {
            driver.FindElement(By.Id("name")).SendKeys("Test User");
            driver.FindElement(By.Id("email")).SendKeys("test@mail.com");
            driver.FindElement(By.Id("phone")).SendKeys("0771234567");
            driver.FindElement(By.Id("address")).SendKeys("Colombo, Sri Lanka");
        }
    }
}
