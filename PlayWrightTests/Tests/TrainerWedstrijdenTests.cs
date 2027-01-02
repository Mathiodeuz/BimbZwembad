
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PlayWrightTests.Tests;

[TestClass]
[DoNotParallelize]
public class TrainerCompetitionTests : PageTest
{
    private const string BaseUrl = "https://localhost:7031/";

    private const string TrainerEmail =
        "test-trainer@zwemclub.local";

    private const string TrainerPassword =
        "Test!Trainer2027";

    private const string SecondTrainerUsername =
        "zwemclub-trainer-2";

    private const string SecondTrainerPassword =
        "ZwemclubTest!2026";

    private const string CompetitionName =
        "Zwemclub wintermeeting";

    private const int CompetitionId = 2;

    private const int MaleSeriesId = 7;

    private const string OwnSwimmerId =
        "dev-test-zwemmer-eigen";

    private const string OwnSwimmerNumber =
        "TEST-ZW-EIGEN";

    // -------------------------------------------------
    // Login helpers
    // -------------------------------------------------

    private async Task LoginAsTrainerAsync()
    {
        await Page.GotoAsync($"{BaseUrl}Account/Login");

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

    private async Task LoginAsSecondTrainerAsync()
    {
        await Page.GotoAsync($"{BaseUrl}Account/Login");

        await Page.Locator("input[name='Email']")
            .FillAsync(SecondTrainerUsername);

        await Page.Locator("input[name='Wachtwoord']")
            .FillAsync(SecondTrainerPassword);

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
            $"Second trainer login failed. Current URL: {Page.Url}");
    }

    // -------------------------------------------------
    // 1. Available competitions
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerCompetitions_ShouldShowUpcomingCompetition()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync(
            $"{BaseUrl}Trainer/Wedstrijden");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Wedstrijden"
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = CompetitionName
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Link, new()
            {
                Name = "Bekijk wedstrijd en schrijf zwemmers in"
            })
        ).ToBeVisibleAsync();

        // The expired autumn competition must not be listed.
        await Expect(
            Page.GetByText("Zwemclub herfstmeeting")
        ).ToHaveCountAsync(0);
    }

    // -------------------------------------------------
    // 2. Competition series and eligible swimmers
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerCompetitions_ShouldShowOwnEligibleSwimmers()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync(
    $"{BaseUrl}Trainer/Inschrijven/{CompetitionId}?reeksId={MaleSeriesId}",
    new PageGotoOptions
    {
        WaitUntil = WaitUntilState.DOMContentLoaded
    });

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = CompetitionName
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Beschikbare wedstrijdreeksen"
            })
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Zwemmers inschrijven voor 50 meter vrije slag"
            })
        ).ToBeVisibleAsync();

        // The swimmer belonging to this trainer must be selectable.
        var ownSwimmer = Page.Locator("tr").Filter(new()
        {
            HasTextString = OwnSwimmerNumber
        });

        await Expect(ownSwimmer).ToBeVisibleAsync();

        await Expect(
            Page.Locator(
                $"input[name='zwemmerIds'][value='{OwnSwimmerId}']")
        ).ToBeVisibleAsync();

        // The swimmer belonging to another trainer must not appear.
        await Expect(
            Page.GetByText("TEST-ZW-ANDERE")
        ).ToHaveCountAsync(0);

        // The unassigned swimmer must not appear either.
        await Expect(
            Page.GetByText("TEST-ZW-BESCHIKBAAR")
        ).ToHaveCountAsync(0);
    }

    // -------------------------------------------------
    // 3. Register and confirm a swimmer
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerCompetitions_ShouldRegisterAndConfirmOwnSwimmer()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync(
            $"{BaseUrl}Trainer/Inschrijven/{CompetitionId}?reeksId={MaleSeriesId}",
            new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });

        var swimmerCheckbox = Page.Locator(
            $"input[name='zwemmerIds'][value='{OwnSwimmerId}']");

        await Expect(swimmerCheckbox).ToBeVisibleAsync();

        await swimmerCheckbox.CheckAsync();

        // Accept the confirmation dialog.
        Page.Dialog += async (_, dialog) =>
        {
            await dialog.AcceptAsync();
        };

        await Page.GetByRole(AriaRole.Button, new()
        {
            Name = "Geselecteerde zwemmers inschrijven"
        }).ClickAsync();

        // Open the trainer's registrations.
        await Page.GotoAsync(
            $"{BaseUrl}Trainer/MijnInschrijvingen",
            new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Mijn wedstrijdinschrijvingen"
            })
        ).ToBeVisibleAsync();

        var registration = Page.Locator("tr").Filter(new()
        {
            HasTextString = "Eigen Zwemmer"
        });

        await Expect(registration).ToBeVisibleAsync();

        // Newly registered entries must initially be provisional.
        await Expect(
            registration.GetByText("Voorlopig", new()
            {
                Exact = true
            })
        ).ToBeVisibleAsync();

        // Confirm the registration.
        await registration.GetByRole(AriaRole.Button, new()
        {
            Name = "Bevestigen"
        }).ClickAsync();

        // The registration must now be definitive.
        await Expect(
            registration.GetByText("Definitief bevestigd", new()
            {
                Exact = true
            })
        ).ToBeVisibleAsync();

        await Expect(
            registration.GetByText("Reeds bevestigd")
        ).ToBeVisibleAsync();
    }

    // -------------------------------------------------
    // 4. Existing registration overview
    // -------------------------------------------------

    [TestMethod]
    public async Task TrainerCompetitions_ShouldDisplayRegistrationStatuses()
    {
        // This test uses the HasData trainer account, which owns
        // the existing provisional, definitive and cancelled entries.

        await LoginAsSecondTrainerAsync();

        await Page.GotoAsync(
            $"{BaseUrl}Trainer/MijnInschrijvingen");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Mijn wedstrijdinschrijvingen"
            })
        ).ToBeVisibleAsync();

        // Registration 13: provisional.
        var provisional = Page.Locator("tr").Filter(new()
        {
            HasTextString = CompetitionName
        }).Filter(new()
        {
            HasTextString = "Voorlopig"
        });

        Assert.IsTrue(
            await provisional.CountAsync() >= 1,
            "No provisional registrations were found.");

        // Registration 14: definitive.
        var definitive = Page.Locator("tr").Filter(new()
        {
            HasTextString = CompetitionName
        }).Filter(new()
        {
            HasTextString = "Definitief bevestigd"
        });

        Assert.IsTrue(
            await definitive.CountAsync() >= 1,
            "No definitive registrations were found.");

        // Registration 15: cancelled.
        var cancelled = Page.Locator("tr").Filter(new()
        {
            HasTextString = CompetitionName
        }).Filter(new()
        {
            HasTextString = "Geannuleerd"
        });

        Assert.IsTrue(
            await cancelled.CountAsync() >= 1,
            "No cancelled registrations were found.");

        await Expect(
            cancelled.First.GetByText(
                "Kan wegens omstandigheden niet deelnemen.")
        ).ToBeVisibleAsync();
    }
}
