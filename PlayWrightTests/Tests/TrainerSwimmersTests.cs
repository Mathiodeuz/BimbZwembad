
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PlayWrightTests.Tests;

[TestClass]
[DoNotParallelize]
public class TrainerSwimmerTests : PageTest
{
    private const string BaseUrl = "https://localhost:7031/";

    private const string TrainerEmail =
        "test-trainer@zwemclub.local";

    private const string TrainerPassword =
        "Test!Trainer2027";

    // -------------------------------------------------
    // Login helper
    // -------------------------------------------------

    private async Task LoginAsTrainerAsync()
    {
        await Page.GotoAsync(
    $"{BaseUrl}Account/Login",
    new PageGotoOptions
    {
        WaitUntil = WaitUntilState.DOMContentLoaded
    });

        await Page.Locator("input[name='Email']")
            .FillAsync(TrainerEmail);

        await Page.Locator("input[name='Wachtwoord']")
            .FillAsync(TrainerPassword);

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Inloggen"
        }).ClickAsync();

        await Expect(
            Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Trainer dashboard"
            })
        ).ToBeVisibleAsync();

        Assert.IsTrue(
            Page.Url.Contains("/Trainer"),
            $"Trainer login failed. Current URL: {Page.Url}");
    }

    // -------------------------------------------------
    // Helper: swimmer details
    // -------------------------------------------------

    private async Task OpenSwimmerDetailsAsync(string swimmerId)
    {
        await Page.GotoAsync(
            $"{BaseUrl}Trainer/Details/{swimmerId}");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Details van de zwemmer"
            })
        ).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 1. Trainer overview
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_Index_ShouldShowOwnAndAvailableSwimmers()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Mijn zwemmers"
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Beschikbare zwemmers"
            })
        ).ToBeVisibleAsync();

        // Eigen zwemmer moet zichtbaar zijn.
        var ownSwimmer = Page.Locator("tr").Filter(new()
        {
            HasTextString = "TEST-ZW-EIGEN"
        });

        await Expect(ownSwimmer).ToBeVisibleAsync();

        // Beschikbare zwemmer moet zichtbaar zijn.
        var availableSwimmer = Page.Locator("tr").Filter(new()
        {
            HasTextString = "TEST-ZW-BESCHIKBAAR"
        });

        await Expect(availableSwimmer).ToBeVisibleAsync();

        // Zwemmer van een andere trainer mag niet in
        // de eigen of beschikbare lijst verschijnen.
        var otherTrainerSwimmer = Page.Locator("tr").Filter(new()
        {
            HasTextString = "TEST-ZW-ANDERE"
        });

        await Expect(otherTrainerSwimmer).ToHaveCountAsync(0);
    }

    // -------------------------------------------------
    // 2. Own swimmer details
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_ShouldViewOwnSwimmerDetails()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer");

        var ownSwimmer = Page.Locator("tr").Filter(new()
        {
            HasTextString = "TEST-ZW-EIGEN"
        });

        await ownSwimmer.GetByRole(AriaRole.Link, new()
        {
            Name = "Details"
        }).ClickAsync();

        await Expect(
            Page.GetByText("Behoort tot jouw groep")
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByText("TEST-ZW-EIGEN")
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Zwemmer inactief zetten"
            })
        ).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 3. Add available swimmer
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_ShouldAddAvailableSwimmerToOwnGroup()
    {
        await LoginAsTrainerAsync();

        await OpenSwimmerDetailsAsync(
            "dev-test-zwemmer-beschikbaar");

        await Expect(
            Page.GetByText("Geen trainer toegewezen")
        ).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Toevoegen aan mijn groep"
        }).ClickAsync();

        // Na toevoegen moet de zwemmer bij de eigen groep horen.
        await Expect(
            Page.GetByText("Behoort tot jouw groep")
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Zwemmer inactief zetten"
            })
        ).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 4. Remove swimmer from group
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_ShouldRemoveSwimmerFromOwnGroup()
    {
        await LoginAsTrainerAsync();

        await OpenSwimmerDetailsAsync(
            "dev-test-zwemmer-verwijderen");

        await Expect(
            Page.GetByText("Behoort tot jouw groep")
        ).ToBeVisibleAsync();

        // De view vraagt eerst om bevestiging.
        Page.Dialog += async (_, dialog) =>
        {
            await dialog.AcceptAsync();
        };

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Verwijderen uit mijn groep"
        }).ClickAsync();

        // De actieve koppeling moet beëindigd zijn.
        await Expect(
            Page.GetByText("Geen trainer toegewezen")
        ).ToBeVisibleAsync();

        await Expect(
    Page.GetByText("Beëindigd", new() { Exact = true }).First
).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 5. Deactivate and reactivate swimmer
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_ShouldDeactivateAndReactivateOwnSwimmer()
    {
        await LoginAsTrainerAsync();

        await OpenSwimmerDetailsAsync(
            "dev-test-zwemmer-status");

        await Expect(
            Page.GetByText("Behoort tot jouw groep")
        ).ToBeVisibleAsync();

        // Bevestigingsdialoog accepteren.
        Page.Dialog += async (_, dialog) =>
        {
            await dialog.AcceptAsync();
        };

        // Zwemmer inactief zetten.
        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Zwemmer inactief zetten"
        }).ClickAsync();

        await Expect(
            Page.GetByText("Inactief", new()
            {
                Exact = true
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Zwemmer opnieuw actief zetten"
            })
        ).ToBeVisibleAsync();

        // Zwemmer opnieuw actief zetten.
        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Zwemmer opnieuw actief zetten"
        }).ClickAsync();

        await Expect(
            Page.GetByText("Actief", new()
            {
                Exact = true
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Zwemmer inactief zetten"
            })
        ).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 6. Swimmer belonging to another trainer
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerSwimmers_ShouldNotAddSwimmerBelongingToAnotherTrainer()
    {
        await LoginAsTrainerAsync();

        await OpenSwimmerDetailsAsync(
            "dev-test-zwemmer-andere");

        await Expect(
            Page.GetByText("Behoort tot een andere trainer")
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByText(
                "Deze zwemmer behoort momenteel tot een andere trainer. Je kunt deze zwemmer daarom niet aan jouw groep toevoegen."
            )
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Button, new()
            {
                Name = "Toevoegen aan mijn groep"
            })
        ).ToHaveCountAsync(0);
    }
}
