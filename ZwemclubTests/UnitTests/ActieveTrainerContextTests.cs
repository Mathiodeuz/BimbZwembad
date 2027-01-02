using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Models;
using Zwemclub.Services.ActieveTrainerContext;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class ActieveTrainerContextTests
{
    [TestMethod]
    public async Task GetAsync_NietGeauthenticeerd_GeeftNull()
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext());

        var userManager = CreateUserManager(null);
        var sut = new ActieveTrainerContext(accessor, userManager);

        var result = await sut.GetAsync();

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAsync_IngelogdeTrainer_GeeftEigenTrainerInfo()
    {
        var trainer = new CustomUser
        {
            Id = "t-1",
            UserName = "trainer@zwemclub.be",
            IsActief = true,
            IsVerwijderd = false
        };

        var claims = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, "t-1"),
                new Claim(ClaimTypes.Role, "Trainer")
            ],
            authenticationType: "TestAuth");

        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext { User = new ClaimsPrincipal(claims) });

        var userManager = CreateUserManager(trainer);
        var sut = new ActieveTrainerContext(accessor, userManager);

        var result = await sut.GetAsync();

        Assert.IsNotNull(result);
        Assert.AreEqual("t-1", result.ActingUserId);
        Assert.AreEqual("t-1", result.TrainerId);
        Assert.IsFalse(result.IsImpersonating);
    }

    private static UserManager<CustomUser> CreateUserManager(CustomUser? user)
    {
        var store = Substitute.For<IUserStore<CustomUser>>();
        store.FindByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var id = callInfo.Arg<string>();
                return Task.FromResult(user?.Id == id ? user : null);
            });

        return new UserManager<CustomUser>(
            store, null!, null!, [], [], null!, null!, null!,
            NullLogger<UserManager<CustomUser>>.Instance);
    }
}
