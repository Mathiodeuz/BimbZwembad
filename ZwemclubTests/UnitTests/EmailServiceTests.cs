using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class EmailServiceTests
{
    [TestMethod]
    public void ValideerSjabloon_OntbrekendVeld_GooitInvalidOperationException()
    {
        var config = new ConfigurationBuilder().Build();
        var uow = Substitute.For<IUnitOfWork>();
        var sut = new EmailService(config, uow, NullLogger<EmailService>.Instance);

        Assert.ThrowsExactly<InvalidOperationException>(() =>
            sut.ValideerSjabloon("WWReset", "Reset", "<p>Hallo {{Naam}}</p>"));
    }

    [TestMethod]
    public void ValideerSjabloon_AlleVerplichteVeldenAanwezig_Slaagt()
    {
        var config = new ConfigurationBuilder().Build();
        var uow = Substitute.For<IUnitOfWork>();
        var sut = new EmailService(config, uow, NullLogger<EmailService>.Instance);

        sut.ValideerSjabloon(
            "WWReset",
            "Reset",
            "<p>Hallo {{Naam}}, klik <a href='{{WachtwoordResetLink}}'>hier</a>.</p>");
    }

    [TestMethod]
    public async Task SendTemplateEmailAsync_OnbekendSjabloon_GooitInvalidOperationException()
    {
        var config = new ConfigurationBuilder().Build();
        var mailsRepo = Substitute.For<IGenericRepository<Mail>>();
        mailsRepo.GetAllAsync().Returns([]);

        var uow = Substitute.For<IUnitOfWork>();
        uow.Mails.Returns(mailsRepo);

        var sut = new EmailService(config, uow, NullLogger<EmailService>.Instance);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            sut.SendTemplateEmailAsync("BestaatNiet", "lid@zwemclub.be"));
    }
}
