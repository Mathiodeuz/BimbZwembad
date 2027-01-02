using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.Services.ActieveTrainerContext;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class ActieveTrainerContextIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task GetAsync_IngelogdeTrainerInDb_GeeftActieveTrainerInfo()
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
        var trainer = new CustomUser
        {
            Id = "t-int-1",
            UserName = "trainer@zwemclub.be",
            Email = "trainer@zwemclub.be",
            IsActief = true,
            IsVerwijderd = false
        };
        await userManager.CreateAsync(trainer, "SterkWachtwoord!123");

        var claims = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, trainer.Id),
                new Claim(ClaimTypes.Role, "Trainer")
            ],
            authenticationType: "TestAuth");

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(claims),
            Session = Substitute.For<ISession>()
        };

        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(httpContext);

        var sut = new ActieveTrainerContext(accessor, userManager);
        var result = await sut.GetAsync();

        Assert.IsNotNull(result);
        Assert.AreEqual("t-int-1", result.ActingUserId);
        Assert.AreEqual("t-int-1", result.TrainerId);
        Assert.IsFalse(result.IsImpersonating);
    }
}
