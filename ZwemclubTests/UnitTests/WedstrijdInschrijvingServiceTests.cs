using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.WedstrijdInschrijvingService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class WedstrijdInschrijvingServiceTests
{
    [TestMethod]
    public async Task RegistreerZwemmersAsync_LegeTrainerId_GooitException()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var email = Substitute.For<IEmailService>();
        var sut = new WedstrijdInschrijvingService(
            uow, email, null!, NullLogger<WedstrijdInschrijvingService>.Instance);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            sut.RegistreerZwemmersAsync("", 1, ["z-1"]));
    }

    [TestMethod]
    public async Task RegistreerZwemmersAsync_GeenZwemmers_GooitException()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var email = Substitute.For<IEmailService>();
        var sut = new WedstrijdInschrijvingService(
            uow, email, null!, NullLogger<WedstrijdInschrijvingService>.Instance);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            sut.RegistreerZwemmersAsync("t-1", 1, []));
    }

}
