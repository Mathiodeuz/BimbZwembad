using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.KindLeeftijdMeldingService;

namespace ZwemclubTests.UnitTests;

[TestClass]
public class KindLeeftijdMeldingServiceTests
{
    private static async Task<ZwemclubContext> CreateSqlContextAsync()
    {
        var dbName = $"Zwemclub_KindLeeftijd_{Guid.NewGuid():N}";
        var connectionString =
            $"Server=(localdb)\\mssqllocaldb;Database={dbName};Trusted_Connection=True;MultipleActiveResultSets=true";

        var options = new DbContextOptionsBuilder<ZwemclubContext>()
            .UseSqlServer(connectionString)
            .Options;

        var context = new ZwemclubContext(options);
        await context.Database.MigrateAsync();
        return context;
    }

    private static UserManager<CustomUser> CreateUserManager(params CustomUser[] users)
    {
        var store = Substitute.For<IUserStore<CustomUser>>();
        store.FindByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var id = call.Arg<string>();
                return Task.FromResult(users.FirstOrDefault(u => u.Id == id));
            });

        return new UserManager<CustomUser>(
            store,
            optionsAccessor: null!,
            passwordHasher: null!,
            userValidators: [],
            passwordValidators: [],
            keyNormalizer: null!,
            errors: null!,
            services: null!,
            logger: NullLogger<UserManager<CustomUser>>.Instance);
    }

    [TestMethod]
    public async Task VerwerkZestienJaarMeldingenAsync_KindExactZestien_StuurtMailEnSlaatMeldingOp()
    {
        await using var context = await CreateSqlContextAsync();

        try
        {
            var ouder = new CustomUser { Id = "o-1", Voornaam = "Jan", Email = "jan@zwemclub.be", IsActief = true };
            var kind = new CustomUser
            {
                Id = "k-1",
                Voornaam = "Liam",
                Naam = "Peeters",
                UniekNummer = "ZW-101",
                Geboortedatum = DateOnly.FromDateTime(DateTime.Today.AddYears(-16)),
                IsActief = true
            };

            context.Users.AddRange(ouder, kind);
            kind.VoogdenAlsZwemmer.Add(new()
            {
                ZwemmerId = kind.Id,
                Zwemmer = kind,
                VoogdId = ouder.Id,
                Voogd = ouder
            });
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();

            var emailService = Substitute.For<IEmailService>();
            var sut = new KindLeeftijdMeldingService(
                context,
                CreateUserManager(ouder, kind),
                emailService,
                NullLogger<KindLeeftijdMeldingService>.Instance);

            await sut.VerwerkZestienJaarMeldingenAsync();

            await emailService.Received(1).SendTemplateEmailAsync(
                "KindZestienJaar",
                "jan@zwemclub.be",
                Arg.Is<IReadOnlyDictionary<string, string>?>(v =>
                    v != null
                    && v["OuderNaam"] == "Jan"
                    && v["KindNaam"] == "Liam Peeters"
                    && v["UniekNummer"] == "ZW-101"));

            var meldingen = await context.Set<KindLeeftijdMelding>().ToListAsync();
            Assert.AreEqual(1, meldingen.Count);
            Assert.AreEqual("k-1", meldingen[0].KindUserId);
            Assert.AreEqual("o-1", meldingen[0].OuderUserId);
            Assert.AreEqual(16, meldingen[0].MijlpaalLeeftijd);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync();
        }
    }
}
