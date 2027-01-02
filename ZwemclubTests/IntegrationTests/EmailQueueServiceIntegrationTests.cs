using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailQueueService;
using Zwemclub.Services.EmailService;

namespace ZwemclubTests.Integration;

[TestClass]
public class EmailQueueServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    private static async Task<ZwemclubContext> CreateFreshContextAsync()
    {
        var options = new DbContextOptionsBuilder<ZwemclubContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        var context = new ZwemclubContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        return context;
    }

    [TestMethod]
    public async Task VerwerkWachtrijAsync_BijFout_PersisteertPogingEnFoutmeldingInDb()
    {
        await using var context = await CreateFreshContextAsync();

     var item = new EmailQueue
      {
       SjabloonNaam = "TestSjabloon",
       Ontvanger = "lid@zwemclub.be",
       Onderwerp = "Test",
       Body = "<p>Hallo</p>",
       IsVerzonden = false,
       AantalPogingen = 0,
       VolgendePoging = DateTime.UtcNow.AddMinutes(-1)
      }; 


        context.Set<EmailQueue>().Add(item);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var uow = new UnitOfWork(context);
        var emailService = Substitute.For<IEmailService>();
        emailService.SendQueuedEmailAsync(Arg.Any<EmailQueue>())
            .Returns(_ => Task.FromException(new InvalidOperationException("SMTP down")));

        var sut = new EmailQueueService(uow, emailService, NullLogger<EmailQueueService>.Instance);

        await sut.VerwerkWachtrijAsync();

        var uitDb = await context.Set<EmailQueue>().FindAsync(item.Id);
        Assert.IsNotNull(uitDb);
        Assert.AreEqual(1, uitDb.AantalPogingen);
        Assert.IsFalse(uitDb.IsVerzonden);
        Assert.IsNotNull(uitDb.LaatsteFoutmelding);
    }
}
