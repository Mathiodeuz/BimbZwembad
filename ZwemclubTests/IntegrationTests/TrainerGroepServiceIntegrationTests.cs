using Microsoft.EntityFrameworkCore;
using Zwemclub.Data;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.TrainerGroepService;

namespace ZwemclubTests.Integration;

[TestClass]
public class TrainerGroepServiceIntegrationTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=Zwemclub_IntegrationTests;Trusted_Connection=True;MultipleActiveResultSets=true";

    [TestMethod]
    public async Task GetZwemmerDetailsAsync_VerwijderdeZwemmerInDb_GeeftNull()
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
            UserName = "zwemmer@zwemclub.be",
            NormalizedUserName = "ZWEMMER@ZWEMCLUB.BE",
            Email = "zwemmer@zwemclub.be",
            NormalizedEmail = "ZWEMMER@ZWEMCLUB.BE",
            IsVerwijderd = true
        };

        context.Users.Add(zwemmer);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var sut = new TrainerGroepService(new UnitOfWork(context));
        var result = await sut.GetZwemmerDetailsAsync("z-int-1");

        Assert.IsNull(result);
    }
}
