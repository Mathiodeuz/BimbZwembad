using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data.Repository;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailQueueService;
using Zwemclub.Services.EmailService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class EmailQueueServiceTests
{
    [TestMethod]
    public async Task VerwerkWachtrijAsync_BijFout_VerhoogtPogingenEnZetVolgendePoging()
    {
        var item = new EmailQueue
        {
            Id = 1,
            Ontvanger = "lid@zwemclub.be",
            IsVerzonden = false,
            AantalPogingen = 0,
            VolgendePoging = DateTime.UtcNow.AddMinutes(-1)
        };

        var uow = Substitute.For<IUnitOfWork>();
        var queueRepo = Substitute.For<IGenericRepository<EmailQueue>>();
        queueRepo.GetAllAsync().Returns([item]);
        uow.EmailQueues.Returns(queueRepo);

        var emailService = Substitute.For<IEmailService>();
        emailService.SendQueuedEmailAsync(item)
            .Returns(_ => Task.FromException(new InvalidOperationException("SMTP down")));

        var sut = new EmailQueueService(uow, emailService, NullLogger<EmailQueueService>.Instance);

        await sut.VerwerkWachtrijAsync();

        Assert.AreEqual(1, item.AantalPogingen);
        Assert.IsFalse(item.IsVerzonden);
        Assert.IsNotNull(item.LaatsteFoutmelding);
        await uow.Received(1).SaveChangesAsync();
    }
}
