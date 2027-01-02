using Microsoft.EntityFrameworkCore;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.WedstrijdResultaatService;

namespace ZwemclubTests.Integration;

[TestClass]
public class WedstrijdResultaatServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task GetAfgelopenWedstrijdenAsync_GebruiktEchteDbFilterLogica()
    {
        var options = new DbContextOptionsBuilder<ZwemclubContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        await using var context = new ZwemclubContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();

        var plaats = new Plaats
        {
            Naam = "Testzwembad"
        
        };

        context.Plaatsen.Add(plaats);
        await context.SaveChangesAsync();

        var vandaag = DateOnly.FromDateTime(DateTime.Today);
        context.Wedstrijden.AddRange(
            new Wedstrijd { Naam = "Gisteren", Datum = vandaag.AddDays(-1), IsVerwijderd = false, PlaatsId = plaats.Id },
            new Wedstrijd { Naam = "Verwijderd", Datum = vandaag.AddDays(-2), IsVerwijderd = true, PlaatsId = plaats.Id },
            new Wedstrijd { Naam = "Morgen", Datum = vandaag.AddDays(1), IsVerwijderd = false, PlaatsId = plaats.Id });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var sut = new WedstrijdResultaatService(new UnitOfWork(context));
        var result = await sut.GetAfgelopenWedstrijdenAsync();

        
        Assert.IsTrue(result.Any(w => w.Naam == "Gisteren"));
        Assert.IsTrue(result.Any(w => w.Naam == "Zwemclub herfstmeeting"));
        Assert.IsFalse(result.Any(w => w.Naam == "Verwijderd"));
        Assert.IsFalse(result.Any(w => w.Naam == "Morgen"));

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Gisteren", result[0].Naam);
    }
}

