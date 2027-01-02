using Microsoft.EntityFrameworkCore;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.WedstrijdService;
using Zwemclub.ViewModels.Wedstrijden;

namespace ZwemclubTests.Integration;

[TestClass]
[TestCategory("Integration")]
public class WedstrijdServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task GetWedstrijdenVoorZwemmerAsync_MaptStatussenUitDbCorrect()
    {
        var options = new DbContextOptionsBuilder<ZwemclubContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        await using var context = new ZwemclubContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();

        var zwemmer = new CustomUser
        {
            Id = "z-int-1",
            UserName = "zwemmer1@zwemclub.be",
            NormalizedUserName = "ZWEMMER1@ZWEMCLUB.BE",
            Email = "zwemmer1@zwemclub.be",
            NormalizedEmail = "ZWEMMER1@ZWEMCLUB.BE",
            UniekNummer = "UNIEK-Z-INT-1"
        };

        var trainer = new CustomUser
        {
            Id = "t-int-1",
            UserName = "trainer1@zwemclub.be",
            NormalizedUserName = "TRAINER1@ZWEMCLUB.BE",
            Email = "trainer1@zwemclub.be",
            NormalizedEmail = "TRAINER1@ZWEMCLUB.BE",
            UniekNummer = "UNIEK-T-INT-1"
        };

        var geslacht = await context.Geslachten.FirstAsync();

        var plaats = new Plaats { Naam = "Zwembad Noord" };
        var reeksType = new ReeksType { Naam = "100m Vrije Slag" };
        var wedstrijd = new Wedstrijd
        {
            Naam = "Voorjaarsbeker",
            Datum = new DateOnly(2026, 4, 12),
            DeadlineInschrijven = new DateTime(2026, 4, 1),
            Plaats = plaats
        };
        var reeks = new WedstrijdReeks
        {
            Wedstrijd = wedstrijd,
            Startuur = "09:30",
            ReeksType = reeksType,
            GeslachtId = geslacht.Id
        };

        context.Users.AddRange(zwemmer, trainer);
        context.InschrijvingWedstrijden.AddRange(
            new InschrijvingWedstrijd
            {
                ZwemmerId = zwemmer.Id,
                TrainerId = trainer.Id,
                WedstrijdReeks = reeks
            },
            new InschrijvingWedstrijd
            {
                ZwemmerId = zwemmer.Id,
                TrainerId = trainer.Id,
                WedstrijdReeks = reeks,
                DatumDefinitief = DateTime.UtcNow
            },
            new InschrijvingWedstrijd
            {
                ZwemmerId = zwemmer.Id,
                TrainerId = trainer.Id,
                WedstrijdReeks = reeks,
                DatumAnnulatie = DateTime.UtcNow,
                RedenAnnulatie = "Blessure"
            });
        foreach (var entry in context.ChangeTracker.Entries<CustomUser>())
    {
    Console.WriteLine($"{entry.Entity.Id} -> UniekNummer='{entry.Entity.UniekNummer}'");
    }

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var sut = new WedstrijdService(new UnitOfWork(context));
        var result = await sut.GetWedstrijdenVoorZwemmerAsync(zwemmer.Id);

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(InschrijvingStatusType.Ingeschreven, result[0].Status);
        Assert.AreEqual(InschrijvingStatusType.Bevestigd, result[1].Status);
        Assert.AreEqual(InschrijvingStatusType.Geannuleerd, result[2].Status);
    }
}

