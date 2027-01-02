using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class EmailServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task SendTemplateEmailAsync_MetBestaandSjabloon_VoegtItemToeAanEmailQueue()
    {
        var options = new DbContextOptionsBuilder<ZwemclubContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        await using var context = new ZwemclubContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();

context.Mails.Add(new Mail
{
    Naam = "Welkom",
    Onderwerp = "Welkom {{Naam}}",
    Body = "<p>Hallo {{Naam}}</p>",
    IsSjabloon = true
});
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["MailSettings:From"] = "noreply@zwemclub.be",
        ["MailSettings:Host"] = "127.0.0.1",
        ["MailSettings:Port"] = "2525"
    })
    .Build();
        var sut = new EmailService(config, new UnitOfWork(context), NullLogger<EmailService>.Instance);

        var countInDb = await context.Mails.IgnoreQueryFilters().CountAsync(m => m.Naam == "Welkom");

        await sut.SendTemplateEmailAsync(
            "Welkom",
            "lid@zwemclub.be",
            new Dictionary<string, string> { ["Naam"] = "Lotte" });

        var queued = await context.Set<EmailQueue>().SingleOrDefaultAsync();
        Assert.IsNotNull(queued);
        Assert.AreEqual("lid@zwemclub.be", queued.Ontvanger);
        Assert.AreEqual("Welkom Lotte", queued.Onderwerp);
    }
}
