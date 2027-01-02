
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;

namespace PlayWrightTests.Tests;

[TestClass]
public class TrainerDashboardTests : PageTest
{
    private const string BaseUrl = "https://localhost:7031/";

    private const string TrainerEmail = "test-trainer@zwemclub.local";
    private const string TrainerPassword = "Test!Trainer2027";

    [TestInitialize]
    public async Task Setup()
    {
        await Page.GotoAsync($"{BaseUrl}Account/Login");
    }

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

        Console.WriteLine($"URL after login: {Page.Url}");

        Assert.IsTrue(
            Page.Url.Contains("/Trainer"),
            $"Trainer login failed. Current URL: {Page.Url}\n" +
            await Page.Locator("body").InnerTextAsync()
        );
    }

    [TestMethod]
    public async Task TrainerDashboard_ShouldLoadSuccessfully()
    {
        await LoginAsTrainerAsync();

       

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/Trainer/Dashboard/?$")
        );

        await Expect(
            Page.GetByRole(AriaRole.Heading, new()
            {
                Name = "Welkom op je dashboard!"
            })
        ).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task TrainerDashboard_ShouldDisplayNavigationLinks()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer/Dashboard");

        await Expect(Page.Locator("a[href='/Trainer']"))
            .ToBeVisibleAsync();

        await Expect(Page.Locator("a[href='/Trainer/MijnInschrijvingen']"))
            .ToBeVisibleAsync();

        await Expect(Page.Locator("a[href='/Trainer/Wedstrijden']"))
            .ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task TrainerDashboard_ShouldNavigateToMySwimmers()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer/Dashboard");

        await Page.Locator("a[href='/Trainer']").ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/Trainer/?$")
        );

        await Expect(Page.GetByRole(AriaRole.Heading, new()
        {
            Name = "Groepsleden beheren"
        })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task TrainerDashboard_ShouldNavigateToMyRegistrations()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer/Dashboard");

        await Page.Locator("a[href='/Trainer/MijnInschrijvingen']")
            .ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/Trainer/MijnInschrijvingen/?$")
        );
    }

    [TestMethod]
    public async Task TrainerDashboard_ShouldNavigateToCompetitions()
    {
        await LoginAsTrainerAsync();

        await Page.GotoAsync($"{BaseUrl}Trainer/Dashboard");

        await Page.Locator("a[href='/Trainer/Wedstrijden']")
            .ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/Trainer/Wedstrijden/?$")
        );

        await Expect(Page.GetByRole(AriaRole.Heading, new()
        {
            Name = "Wedstrijden"
        })).ToBeVisibleAsync();
    }
}
