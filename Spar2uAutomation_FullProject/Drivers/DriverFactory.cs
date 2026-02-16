
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Spar2uAutomation.Drivers
{
    public static class DriverFactory
    {
        public static IWebDriver InitDriver()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }
    }
}
