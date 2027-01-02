using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.Services.GebruikerVerwijderService;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class GebruikerVerwijderServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task VerwijderGebruikerAsync_AnonimiseertEnDeactiveertInDb()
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

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await roleManager.CreateAsync(new IdentityRole("Zwemmer"));

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<CustomUser>>();
        var gebruiker = new CustomUser
        {
            Id = "u-int-1",
            UserName = "jan@zwemclub.be",
            Email = "jan@zwemclub.be",
            Voornaam = "Jan",
            Naam = "Janssens",
            IsActief = true,
            IsVerwijderd = false
        };

        var createResult = await userManager.CreateAsync(gebruiker, "SterkWachtwoord!123");
        Assert.IsTrue(createResult.Succeeded);
        await userManager.AddToRoleAsync(gebruiker, "Zwemmer");

        var env = Substitute.For<IWebHostEnvironment>();
        env.WebRootPath.Returns(Path.GetTempPath());

        var sut = new GebruikerVerwijderService(userManager, env);
        var result = await sut.VerwijderGebruikerAsync(gebruiker);

        Assert.IsTrue(result.Succeeded);

   context.ChangeTracker.Clear();
   var uitDb = await context.Users
       .IgnoreQueryFilters()
       .SingleOrDefaultAsync(u => u.Id == "u-int-1");

    Assert.IsNotNull(uitDb);
    Assert.IsFalse(uitDb.IsActief);
    Assert.IsTrue(uitDb.IsVerwijderd);
    Assert.AreEqual("<<Verwijderd>>", uitDb.Voornaam);
    }
}
