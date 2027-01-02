
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using System.Text.RegularExpressions;

namespace PlayWrightTests.Tests
{
    [TestClass]
    public class HomePageTests : PageTest
    {
        private const string BaseUrl = "https://localhost:7031/";

        private ILocator MainNavigation =>
            Page.Locator("#hoofdnavigatie");

        [TestInitialize]
        public async Task NavigateToHomePage()
        {
            await Page.GotoAsync(BaseUrl);
        }

        [TestMethod]
        public async Task HomePage_ShouldLoadSuccessfully()
        {
            await Expect(
                Page.GetByRole(
                    AriaRole.Heading,
                    new() { Name = "Welkom bij De Waterratten!" }
                )
            ).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task HomePage_ShouldDisplayNavigationLinks()
        {
            await Expect(MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Home" }
            )).ToBeVisibleAsync();

            await Expect(MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Wedstrijden" }
            )).ToBeVisibleAsync();

            await Expect(MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Fotos" }
            )).ToBeVisibleAsync();

            await Expect(MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Contact" }
            )).ToBeVisibleAsync();

            await Expect(MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Login" }
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task HomePage_ShouldNavigateToCompetitions()
        {
            await MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Wedstrijden" }
            ).ClickAsync();

            await Expect(Page).ToHaveURLAsync(
                new Regex(@"/Wedstrijden/?$")
            );
        }

        [TestMethod]
        public async Task HomePage_ShouldNavigateToContact()
        {
            await MainNavigation.GetByRole(
                AriaRole.Link,
                new() { Name = "Contact" }
            ).ClickAsync();

            await Expect(Page).ToHaveURLAsync(
                new Regex(@"/Contact/?$")
            );
        }

        [TestMethod]
        public async Task HomePage_ShouldDisplayRegistrationLink()
        {
            await Expect(Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Inschrijven", Exact = true }
            )).ToBeVisibleAsync();
        }
    }
}
