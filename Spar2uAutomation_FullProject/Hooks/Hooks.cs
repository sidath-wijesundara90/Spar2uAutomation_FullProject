
using OpenQA.Selenium;
using Reqnroll;
using Spar2uAutomation.Drivers;

namespace Spar2uAutomation.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _context;

        public Hooks(ScenarioContext context)
        {
            _context = context;
        }

        [BeforeScenario]
        public void Setup()
        {
            var driver = DriverFactory.InitDriver();
            driver.Navigate().GoToUrl("https://spar2u.lk");

            _context["WEB_DRIVER"] = driver;
        }

        [AfterScenario]
        public void TearDown()
        {
            if (_context.TryGetValue("WEB_DRIVER", out IWebDriver driver))
            {
                driver.Quit();
            }
        }
    }
}
