using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.WedstrijdResultaatService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class WedstrijdResultaatServiceTests
{
    [TestMethod]
    public async Task GetResultatenInvoerAsync_LegeTrainerId_GooitException()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var sut = new WedstrijdResultaatService(uow);

           await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
                sut.GetResultatenInvoerAsync(1, ""));

    }

    [TestMethod]
    public async Task GetAfgelopenWedstrijdenAsync_FiltertVerwijderdEnToekomstig()
    {
        var vandaag = DateOnly.FromDateTime(DateTime.Today);
        var wedstrijden = new List<Wedstrijd>
        {
            new() { Id = 1, Naam = "Gisteren", Datum = vandaag.AddDays(-1), IsVerwijderd = false },
            new() { Id = 2, Naam = "Verwijderd", Datum = vandaag.AddDays(-2), IsVerwijderd = true },
            new() { Id = 3, Naam = "Morgen", Datum = vandaag.AddDays(1), IsVerwijderd = false }
        };

        var repo = Substitute.For<IWedstrijdRepository>();
        repo.GetAlleWedstrijdenAsync().Returns(wedstrijden);

        var uow = Substitute.For<IUnitOfWork>();
        uow.Wedstrijden.Returns(repo);

        var sut = new WedstrijdResultaatService(uow);

        var result = await sut.GetAfgelopenWedstrijdenAsync();

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[0].Id);
    }
}
