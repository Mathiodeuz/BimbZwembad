using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.Services.TrainerMeldingService;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class TrainerMeldingServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task VerstuurWekelijksOverzicht_GeenZwemmersInDb_StuurtGeenMail()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ZwemclubContext>(opt => opt.UseSqlServer(ConnectionString));
        services.AddIdentityCore<CustomUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ZwemclubContext>();

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ZwemclubContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<CustomUser>>();
        var uow = new UnitOfWork(context);
        var groepService = new TrainerGroepService(uow);
        var emailService = Substitute.For<IEmailService>();

        var sut = new TrainerMeldingService(
            uow, groepService, userManager, emailService, NullLogger<TrainerMeldingService>.Instance);

        await sut.VerstuurWekelijksOverzichtNietGekoppeldeZwemmersAsync();

        await emailService.DidNotReceive().SendTemplateEmailAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<IReadOnlyDictionary<string, string>?>());

            
    }
}
