using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;

namespace PlayWrightTests.Tests
{
    [TestClass]
    public class HomePageTests : PageTest
    {
        [TestMethod]
        public async Task HomePage_ShouldLoadSuccessfully()
        {
            await Page.GotoAsync("https://localhost:7031/");
                       await Expect(Page).ToHaveTitleAsync(
                new Regex("De Waterratten"));
        }
    }
}
