using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.TrainerGroepService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class TrainerGroepServiceTests
{
    [TestMethod]
    public async Task GetZwemmerDetailsAsync_VerwijderdeZwemmer_GeeftNull()
    {
        var zwemmer = new CustomUser { Id = "z-1", IsVerwijderd = true };
        var uow = Substitute.For<IUnitOfWork>();
        var gebruikersRepo = Substitute.For<IGebruikerRepository>();
        gebruikersRepo.GetByIdAsync("z-1").Returns(zwemmer);
        uow.Gebruikers.Returns(gebruikersRepo);

        var sut = new TrainerGroepService(uow);

        var result = await sut.GetZwemmerDetailsAsync("z-1");

        Assert.IsNull(result);
    }
}
