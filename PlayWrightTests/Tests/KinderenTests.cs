using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PlayWrightTests.Tests
{
    [TestClass]
    [DoNotParallelize] // De tests delen dezelfde database en testaccounts.
    public class KinderenTests : PageTest
    {
        private const string BaseUrl = "https://localhost:7031/";

        private const string Ouder5Email = "ouder5@test.be";
        private const string Ouder6Email = "ouder6@test.be";
        private const string OuderPassword = "ZwemclubTest!2026";

        private const string ZwemmerEmail = "test-zwemmer@zwemclub.local";
        private const string ZwemmerPassword = "Test!Zwemmer2027";

        private const string GeboortedatumKind = "2015-05-10";
        private const string GeboortedatumZwemmer = "2008-05-10";

        private const string NietGevondenMelding =
            "Geen actief kindaccount gevonden met deze combinatie van uniek nummer en geboortedatum.";

        private ILocator LogoutKnop =>
            Page.GetByRole(AriaRole.Button, new() { Name = "Logout" });

        private ILocator KinderenTitel =>
            Page.GetByRole(AriaRole.Heading, new() { Name = "Kinderen beheren" });

        // --------------------------------------------------
        // HELPERS
        // --------------------------------------------------

        private async Task GaNaarAsync(string pad)
        {
            await Page.GotoAsync(
                $"{BaseUrl}{pad}",
                new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        }

        private async Task LoginAsync(string email, string wachtwoord = OuderPassword)
        {
            await GaNaarAsync("Account/Login");

            await Page.Locator("input[name='Email']").FillAsync(email);
            await Page.Locator("input[name='Wachtwoord']").FillAsync(wachtwoord);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Inloggen" }).ClickAsync();

            // Wacht tot het inloggen echt gelukt is.
            await Expect(LogoutKnop).ToBeVisibleAsync();
        }

        private async Task LogoutAsync()
        {
            await LogoutKnop.ClickAsync();

            // Wacht tot het uitloggen klaar is.
            await Expect(LogoutKnop).ToHaveCountAsync(0);
        }

        private async Task VulKindFormulierInAsync(
            string voornaam,
            string naam,
            string geboortedatum)
        {
            await GaNaarAsync("Kinderen/Toevoegen");

            await Page.Locator("input[name='Voornaam']").FillAsync(voornaam);
            await Page.Locator("input[name='Naam']").FillAsync(naam);
            await Page.Locator("input[name='Geboortedatum']").FillAsync(geboortedatum);
            await Page.Locator("select[name='GeslachtId']").SelectOptionAsync("1");

            await Page.GetByRole(AriaRole.Button, new() { Name = "Kind opslaan en koppelen" })
                .ClickAsync();
        }

        // Maakt een kind met een unieke naam en geeft de naam en het unieke nummer terug.
        private async Task<(string VolledigeNaam, string Nummer)> AddChildAsync(
            string prefix,
            string geboortedatum = GeboortedatumKind)
        {
            var voornaam = $"{prefix}{DateTime.UtcNow:HHmmssfff}";
            var volledigeNaam = $"{voornaam} Test";

            await VulKindFormulierInAsync(voornaam, "Test", geboortedatum);
            await Expect(KinderenTitel).ToBeVisibleAsync();

            var rij = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = volledigeNaam });
            await Expect(rij).ToBeVisibleAsync();

            var rijTekst = await rij.InnerTextAsync();
            var match = Regex.Match(rijTekst, @"ZC-\d{4,}");

            Assert.IsTrue(
                match.Success,
                $"Geen uniek nummer gevonden voor {volledigeNaam}. Rij: {rijTekst}");

            return (volledigeNaam, match.Value);
        }

        private async Task SubmitExistingChildLinkAsync(
            string uniekNummer,
            string geboortedatum)
        {
            await GaNaarAsync("Kinderen/BestaandKindKoppelen");

            await Page.Locator("input[name='UniekNummer']").FillAsync(uniekNummer);
            await Page.Locator("input[name='Geboortedatum']").FillAsync(geboortedatum);
            await Page.GetByRole(AriaRole.Button, new() { Name = "Kind koppelen" }).ClickAsync();
        }

        private async Task<(ILocator Rij, ILocator Modal)> OpenUnlinkModalForNewChildAsync(
            string geboortedatum = GeboortedatumKind)
        {
            await LoginAsync(Ouder5Email);

            var (volledigeNaam, nummer) = await AddChildAsync("Ontkoppel", geboortedatum);
            var rij = Page.GetByRole(AriaRole.Row).Filter(new() { HasText = nummer });

            await rij.GetByRole(AriaRole.Button, new() { Name = "Kind ontkoppelen" })
                .ClickAsync();

            var modal = Page.Locator("#ontkoppelModal");
            await Expect(modal).ToBeVisibleAsync();

            // De knop in de rij moet het juiste kind al geselecteerd hebben.
            await Expect(modal.Locator("select[name='KindId'] option:checked"))
                .ToHaveTextAsync($"{volledigeNaam} ({nummer})");

            return (rij, modal);
        }

        private static ILocator OntkoppelKnop(ILocator modal) =>
            modal.GetByRole(AriaRole.Button, new() { Name = "Ontkoppelen & versturen" });

        // --------------------------------------------------
        // OVERZICHT
        // --------------------------------------------------

        [TestMethod]
        public async Task Parent_ShouldSeeOwnLinkedChildren()
        {
            await LoginAsync(Ouder5Email);

            await Expect(KinderenTitel).ToBeVisibleAsync();
            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = "Emma Willems" }))
                .ToBeVisibleAsync();
            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = "ZC-0006" }))
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task ParentWithoutLinkedChildren_ShouldNotSeeOtherParentsChildren()
        {
            await LoginAsync(Ouder6Email);

            await Expect(KinderenTitel).ToBeVisibleAsync();
            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = "Emma Willems" }))
                .ToHaveCountAsync(0);
            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = "ZC-0006" }))
                .ToHaveCountAsync(0);
        }

        // --------------------------------------------------
        // KIND TOEVOEGEN
        // --------------------------------------------------

        [TestMethod]
        public async Task Parent_ShouldAddChildYoungerThan16()
        {
            await LoginAsync(Ouder5Email);

            var (volledigeNaam, _) = await AddChildAsync("TestKind", GeboortedatumKind);

            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = volledigeNaam }))
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Parent_ShouldAddChildOlderThan16()
        {
            await LoginAsync(Ouder5Email);

            var (volledigeNaam, _) = await AddChildAsync("TestZwemmer", GeboortedatumZwemmer);

            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = volledigeNaam }))
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Parent_ShouldNotAddChildWithFutureBirthDate()
        {
            await LoginAsync(Ouder5Email);

            var morgen = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            await VulKindFormulierInAsync("Toekomstig", "Kind", morgen);

            await Expect(Page.GetByText("Geboortedatum kan niet in de toekomst liggen."))
                .ToBeVisibleAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/Kinderen/Toevoegen"));
        }

        // --------------------------------------------------
        // BESTAAND KIND KOPPELEN
        // --------------------------------------------------

        [TestMethod]
        public async Task Parent_ShouldLinkExistingChild()
        {
            await LoginAsync(Ouder5Email);
            var (_, nummer) = await AddChildAsync("LinkKind");
            await LogoutAsync();

            await LoginAsync(Ouder6Email);
            await SubmitExistingChildLinkAsync(nummer, GeboortedatumKind);

            await Expect(KinderenTitel).ToBeVisibleAsync();
            await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = nummer }))
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Parent_ShouldNotLinkChildWithIncorrectUniqueNumber()
        {
            await LoginAsync(Ouder6Email);

            await SubmitExistingChildLinkAsync("ZC-9999", "2010-01-01");

            await Expect(Page.GetByText(NietGevondenMelding)).ToBeVisibleAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/Kinderen/BestaandKindKoppelen"));
        }

        [TestMethod]
        public async Task Parent_ShouldNotLinkChildWithIncorrectBirthDate()
        {
            await LoginAsync(Ouder5Email);
            var (_, nummer) = await AddChildAsync("VerkeerdeDatum");
            await LogoutAsync();

            await LoginAsync(Ouder6Email);
            await SubmitExistingChildLinkAsync(nummer, "2014-05-10");

            await Expect(Page.GetByText(NietGevondenMelding)).ToBeVisibleAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/Kinderen/BestaandKindKoppelen"));
        }

        [TestMethod]
        public async Task Parent_ShouldNotLinkSameChildTwice()
        {
            await LoginAsync(Ouder5Email);
            var (_, nummer) = await AddChildAsync("DubbeleLink");
            await LogoutAsync();

            await LoginAsync(Ouder6Email);
            await SubmitExistingChildLinkAsync(nummer, GeboortedatumKind);
            await Expect(KinderenTitel).ToBeVisibleAsync();

            await SubmitExistingChildLinkAsync(nummer, GeboortedatumKind);

            await Expect(Page.GetByText("Dit kind is al gekoppeld aan jouw account."))
                .ToBeVisibleAsync();
            await Expect(Page).ToHaveURLAsync(new Regex(".*/Kinderen/BestaandKindKoppelen"));
        }

        // --------------------------------------------------
        // OUDER ONTKOPPELT KIND OF ZWEMMER
        // --------------------------------------------------

        [TestMethod]
        public async Task Parent_ShouldUnlinkChildWithPhoneNumber()
        {
            var (rij, modal) = await OpenUnlinkModalForNewChildAsync();

            await modal.Locator("input[name='Telefoonnummer']").FillAsync("0470123456");
            await modal.GetByRole(AriaRole.Checkbox).CheckAsync();
            await OntkoppelKnop(modal).ClickAsync();

            await Expect(Page.GetByText("is ontkoppeld")).ToBeVisibleAsync();
            await Expect(rij).ToHaveCountAsync(0);
        }

        [TestMethod]
        public async Task Parent_ShouldNotUnlinkChildWithoutContactDetails()
        {
            var (rij, modal) = await OpenUnlinkModalForNewChildAsync();

            await modal.GetByRole(AriaRole.Checkbox).CheckAsync();
            await OntkoppelKnop(modal).ClickAsync();

            await Expect(Page.GetByText("Vul minstens een e-mailadres of een telefoonnummer in"))
                .ToBeVisibleAsync();
            await Expect(rij).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Parent_ShouldNotUnlinkChildWithoutConfirmation()
        {
            var (rij, modal) = await OpenUnlinkModalForNewChildAsync();

            await modal.Locator("input[name='Telefoonnummer']").FillAsync("0470123456");
            await OntkoppelKnop(modal).ClickAsync();

            // De verplichte checkbox houdt het formulier tegen.
            await Expect(modal).ToBeVisibleAsync();
            await Page.ReloadAsync();
            await Expect(rij).ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task Parent_ShouldUnlinkSwimmerWithoutContactDetails()
        {
            var (rij, modal) = await OpenUnlinkModalForNewChildAsync(GeboortedatumZwemmer);

            await Expect(modal.Locator("input[name='Email']")).ToBeHiddenAsync();
            await Expect(modal.Locator("input[name='Telefoonnummer']")).ToBeHiddenAsync();

            await modal.GetByRole(AriaRole.Checkbox).CheckAsync();
            await OntkoppelKnop(modal).ClickAsync();

            await Expect(Page.GetByText("is ontkoppeld")).ToBeVisibleAsync();
            await Expect(rij).ToHaveCountAsync(0);
        }

        // --------------------------------------------------
        // ZWEMMER ONTKOPPELT OUDER
        // --------------------------------------------------

        [TestMethod]
        public async Task Swimmer_ShouldUnlinkParent()
        {
            // Voorbereiding: ouder 6 koppelt de testzwemmer.
            await LoginAsync(Ouder6Email);
            await SubmitExistingChildLinkAsync("TEST-ZW-001", "2000-01-01");

            // "Al gekoppeld" is ook goed, bv. na een eerder mislukte run.
            await Expect(KinderenTitel
                    .Or(Page.GetByText("Dit kind is al gekoppeld aan jouw account.")))
                .ToBeVisibleAsync();
            await LogoutAsync();

            // De zwemmer ontkoppelt de ouder.
            await LoginAsync(ZwemmerEmail, ZwemmerPassword);
            await GaNaarAsync("Account/Profiel");

            var ontkoppelLink = Page.GetByRole(AriaRole.Link, new() { Name = "Ouder ontkoppelen" });
            await ontkoppelLink.ClickAsync();

            await Page.Locator("input[name='OuderId'][value='zwemclub-ouder-6']").CheckAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Ouder ontkoppelen" })
                .ClickAsync();

            await Expect(Page.GetByText("De koppeling met")).ToBeVisibleAsync();
            await Expect(ontkoppelLink).ToHaveCountAsync(0);
        }
    }
}