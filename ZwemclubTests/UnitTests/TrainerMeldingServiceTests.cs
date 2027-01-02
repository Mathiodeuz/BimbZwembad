using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.Services.TrainerMeldingService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class TrainerMeldingServiceTests
{
    [TestMethod]
    public async Task VerstuurWekelijksOverzicht_GeenZwemmers_StuurtGeenMail()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var gebruikersRepo = Substitute.For<IGebruikerRepository>();
        gebruikersRepo.GetAllAsync().Returns([]);
        uow.Gebruikers.Returns(gebruikersRepo);

        var groepService = Substitute.For<ITrainerGroepService>();
        groepService.GetBeschikbareZwemmersAsync().Returns([]);

        var emailService = Substitute.For<IEmailService>();

        var sut = new TrainerMeldingService(
            uow, groepService, null!, emailService, NullLogger<TrainerMeldingService>.Instance);

        await sut.VerstuurWekelijksOverzichtNietGekoppeldeZwemmersAsync();

        await emailService.DidNotReceive().SendTemplateEmailAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<IReadOnlyDictionary<string, string>?>());
    }
}
