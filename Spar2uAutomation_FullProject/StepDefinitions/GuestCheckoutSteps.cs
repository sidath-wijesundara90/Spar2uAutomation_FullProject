
using OpenQA.Selenium;
using Reqnroll;
using Spar2uAutomation.Pages;

namespace Spar2uAutomation.StepDefinitions
{
    [Binding]
    public class GuestCheckoutSteps
    {
        private readonly IWebDriver driver;

        private HomePage home;
        private ProductPage product;
        private CartPage cart;
        private CheckoutPage checkout;

        public GuestCheckoutSteps(ScenarioContext context)
        {
            driver = context["WEB_DRIVER"] as IWebDriver;
        }

        [Given("User is on SPAR2U homepage")]
        public void GivenUserIsOnHomepage()
        {
            home = new HomePage(driver);
            product = new ProductPage(driver);
            cart = new CartPage(driver);
            checkout = new CheckoutPage(driver);
        }

        [When("User searches for {string}")]
        public void WhenUserSearchesFor(string productName)
        {
            home.SearchProduct(productName);
        }

        [When("User adds first product to cart")]
        public void WhenUserAddsFirstProduct()
        {
            product.AddFirstProductToCart();
            product.GoToCart();
        }

        [When("User proceeds to checkout")]
        public void WhenUserProceedsToCheckout()
        {
            cart.ProceedToCheckout();
        }

        [Then("User fills guest checkout details")]
        public void ThenUserFillsDetails()
        {
            checkout.FillGuestDetails();
        }
    }
}
