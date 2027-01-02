using Microsoft.AspNetCore.Hosting;
using NSubstitute;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Services.RegistratieService;
using Zwemclub.ViewModels.AccountViewModels;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class RegistratieServiceTests
{
    [TestMethod]
    public async Task RegistreerAsync_OngeldigeRol_GeeftFailedResult()
    {
        var env = Substitute.For<IWebHostEnvironment>();
        var uow = Substitute.For<IUnitOfWork>();
        var sut = new RegistratieService(null!, uow, env);

        var model = new RegistratieViewModel { Rol = "Admin" };
        var result = await sut.RegistreerAsync(model);

        Assert.IsFalse(result.Succeeded);
        Assert.IsTrue(result.Errors.Any(e => e.Description.Contains("Ongeldige rol")));
    }

    [TestMethod]
    public async Task RegistreerAsync_GeenFotoKeuze_GeeftMissingPicturePermission()
    {
        var env = Substitute.For<IWebHostEnvironment>();
        var uow = Substitute.For<IUnitOfWork>();
        var sut = new RegistratieService(null!, uow, env);

        var model = new RegistratieViewModel
        {
            Rol = "Zwemmer",
            CanUsePicture = null
        };

        var result = await sut.RegistreerAsync(model);

        Assert.IsFalse(result.Succeeded);
        Assert.IsTrue(result.Errors.Any(e => e.Code == "MissingPicturePermission"));
    }
}
