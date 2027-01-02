
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace PlayWrightTests.Tests
{
    [TestClass]
    public class LoginTests : PageTest
    {
        private const string BaseUrl = "https://localhost:7031/";

        [TestInitialize]
        public async Task NavigateToLoginPage()
        {
            await Page.GotoAsync($"{BaseUrl}Account/Login");
        }

        private async Task LoginAsync(string email, string password)
        {
            await Page.Locator("input[name='Email']").FillAsync(email);
            await Page.Locator("input[name='Wachtwoord']").FillAsync(password);

            await Page.GetByRole(
                AriaRole.Button,
                new() { Name = "Inloggen" }
            ).ClickAsync();

            // Temporary debugging output
            Console.WriteLine($"Login attempted for: {email}");
            Console.WriteLine($"Current URL: {Page.Url}");
            Console.WriteLine(await Page.Locator("body").InnerTextAsync());
        }

        private void AssertRedirect(string expectedPath)
        {
            var actualPath = new Uri(Page.Url).AbsolutePath;

            StringAssert.Matches(
                actualPath,
                new Regex($"^{Regex.Escape(expectedPath)}/?$")
            );
        }

        // ------------------------------------------------
        // LOGIN PAGE
        // ------------------------------------------------

        [TestMethod]
        public async Task LoginPage_ShouldLoadSuccessfully()
        {
            await Expect(Page.GetByRole(
                AriaRole.Heading,
                new() { Name = "Aanmelden" }
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task LoginPage_ShouldDisplayRequiredLinks()
        {
            await Expect(Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Wachtwoord vergeten?" }
            )).ToBeVisibleAsync();

            await Expect(Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Registreer je" }
            )).ToBeVisibleAsync();
        }

        // ------------------------------------------------
        // VALIDATION AND FAILED LOGIN
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldShowValidationErrors_WhenFieldsAreEmpty()
        {
            await Page.GetByRole(
                AriaRole.Button,
                new() { Name = "Inloggen" }
            ).ClickAsync();

            await Expect(Page.GetByText(
                "Vul je e-mailadres of uniek nummer in."
            )).ToBeVisibleAsync();

            await Expect(Page.GetByText(
                "Wachtwoord is verplicht."
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Login_ShouldShowError_WhenAccountDoesNotExist()
        {
            await LoginAsync(
                "does-not-exist@zwemclub.local",
                "SomePassword123!"
            );

            await Expect(Page.GetByText(
                "Account niet gevonden."
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Login_ShouldShowError_WhenPasswordIsIncorrect()
        {
            await LoginAsync(
                "oudertest@outlook.com",
                "IncorrectPassword123!"
            );

            await Expect(Page.GetByText(
                "Onjuist wachtwoord."
            )).ToBeVisibleAsync();
        }

        // ------------------------------------------------
        // SUCCESSFUL LOGIN - PARENT
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectOuderToKinderen()
        {
            await LoginAsync(
                "oudertest@outlook.com",
                "Test123!"
            );

            AssertRedirect("/Kinderen");
        }

        [TestMethod]
        public async Task Login_ShouldAllowOuderToLoginWithUniqueNumber()
        {
            await LoginAsync(
                "TEST-OUDER-16",
                "Test123!"
            );

            AssertRedirect("/Kinderen");
        }

        // ------------------------------------------------
        // SUCCESSFUL LOGIN - CHILD
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectKindToMijnWedstrijden()
        {
            await LoginAsync(
                "test-kind-16@kind.zwemclub.local",
                "Test!Kind16-2026"
            );

            AssertRedirect("/Wedstrijden/MijnWedstrijden");
        }

        // ------------------------------------------------
        // SUCCESSFUL LOGIN - SWIMMER
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectZwemmerToMijnWedstrijden()
        {
            await LoginAsync(
                "test-zwemmer@zwemclub.local",
                "Test!Zwemmer2027"
            );

            AssertRedirect("/Wedstrijden/MijnWedstrijden");
        }

        // ------------------------------------------------
        // SUCCESSFUL LOGIN - TRAINER
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectTrainerToDashboard()
        {
            await LoginAsync(
                "test-trainer@zwemclub.local",
                "Test!Trainer2027"
            );

            AssertRedirect("/Trainer/Dashboard");
        }

        // ------------------------------------------------
        // SUCCESSFUL LOGIN - CHAIRMAN
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectVoorzitterToBeheer()
        {
            await LoginAsync(
                "test-voorzitter@zwemclub.local",
                "Test!Voorzitter2027"
            );

            AssertRedirect("/Beheer");
        }

        // ------------------------------------------------
        // RETURN URL
        // ------------------------------------------------

        [TestMethod]
        public async Task Login_ShouldRedirectToReturnUrl_WhenReturnUrlIsProvided()
        {
            await Page.GotoAsync(
                $"{BaseUrl}Account/Login?returnUrl=%2FAccount%2FForgot"
            );

            await LoginAsync(
                "oudertest@outlook.com",
                "Test123!"
            );

            AssertRedirect("/Account/Forgot");
        }

        // ------------------------------------------------
        // LOGIN PAGE NAVIGATION
        // ------------------------------------------------

        [TestMethod]
        public async Task LoginPage_ShouldNavigateToForgotPassword()
        {
            await Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Wachtwoord vergeten?" }
            ).ClickAsync();

            AssertRedirect("/Account/Forgot");
        }

        [TestMethod]
        public async Task LoginPage_ShouldNavigateToRegistrationRoleSelection()
        {
            await Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Registreer je" }
            ).ClickAsync();

            AssertRedirect("/Account/KiesRol");
        }


        [TestMethod]
        public async Task Login_ShouldShowError_WhenAccountIsInactive()
        {
            await LoginAsync(
                "test-inactief@zwemclub.local",
                "Test!Inactief2027");

            await Expect(Page.GetByText(
                "Dit account is gedeactiveerd.",
                new() { Exact = true }
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Login_ShouldNotAllowAnonymizedAccount()
        {
            await LoginAsync(
                "verwijderd@verwijderd.be",
                "Test!Verwijderd2027");

            // Het geanonimiseerde account mag niet kunnen inloggen.
            await Expect(Page).ToHaveURLAsync(
                new Regex(".*/Account/Login$")
            );

            await Expect(Page.GetByText(
                "Account niet gevonden.",
                new() { Exact = true }
            )).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Login_ShouldNotRedirectToExternalReturnUrl()
        {
            await Page.GotoAsync(
                $"{BaseUrl}Account/Login?returnUrl=https%3A%2F%2Fgoogle.com");

            await LoginAsync(
                "oudertest@outlook.com",
                "Test123!");

            // De gebruiker moet naar het normale ouderdashboard gaan.
            AssertRedirect("/Kinderen");

            Assert.IsFalse(
                Page.Url.StartsWith(
                    "https://google.com",
                    StringComparison.OrdinalIgnoreCase));
        }

    }
}
