
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Zwemclub.Data.Development;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<CustomUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ZwemclubContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DevelopmentDataSeeder));

        // -------------------------------------------------
        // 1. Rollen controleren
        // -------------------------------------------------

        string[] rollen =
        [
            "Kind",
            "Zwemmer",
            "Ouder",
            "Trainer",
            "Voorzitter"
        ];

        foreach (var rol in rollen)
        {
            if (await roleManager.RoleExistsAsync(rol))
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole(rol));

            ControleerResultaat(result, $"Rol {rol} aanmaken");
        }

        // -------------------------------------------------
        // 2. Bestaande HasData-testaccounts login-klaar maken
        // -------------------------------------------------

        const string hasDataWachtwoord = "ZwemclubTest!2026";

        var hasDataAccounts = new[]
        {
            (Gebruikersnaam: "zwemclub-ouder-5", Rol: "Ouder"),
            (Gebruikersnaam: "zwemclub-ouder-6", Rol: "Ouder"),
            (Gebruikersnaam: "zwemclub-ouder-7", Rol: "Ouder"),

            (Gebruikersnaam: "zwemclub-zwemmer-12", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-13", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-14", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-15", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-16", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-17", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-18", Rol: "Kind"),
            (Gebruikersnaam: "zwemclub-zwemmer-19", Rol: "Zwemmer"),

            (Gebruikersnaam: "zwemclub-trainer", Rol: "Trainer"),
            (Gebruikersnaam: "zwemclub-trainer-2", Rol: "Trainer"),
            (Gebruikersnaam: "zwemclub-trainer-4", Rol: "Trainer"),
            (Gebruikersnaam: "zwemclub-trainer-5", Rol: "Trainer"),

            (Gebruikersnaam: "zwemclub-zwemmer-7", Rol: "Zwemmer"),
            (Gebruikersnaam: "zwemclub-zwemmer-8", Rol: "Zwemmer"),
            (Gebruikersnaam: "zwemclub-zwemmer-9", Rol: "Zwemmer"),
            (Gebruikersnaam: "zwemclub-zwemmer-10", Rol: "Zwemmer"),
            (Gebruikersnaam: "zwemclub-zwemmer-11", Rol: "Zwemmer")
        };

        foreach (var account in hasDataAccounts)
        {
            var gebruiker = await userManager.FindByIdAsync(
                account.Gebruikersnaam);

            if (gebruiker == null)
            {
                throw new InvalidOperationException(
                    $"HasData-testgebruiker '{account.Gebruikersnaam}' " +
                    "werd niet gevonden. Controleer of de migraties zijn uitgevoerd.");
            }

            if (gebruiker.UserName != account.Gebruikersnaam)
            {
                var usernameResult = await userManager.SetUserNameAsync(
                    gebruiker,
                    account.Gebruikersnaam);

                ControleerResultaat(
                    usernameResult,
                    $"Gebruikersnaam instellen voor {account.Gebruikersnaam}");
            }

            var hasPassword = await userManager.HasPasswordAsync(gebruiker);

            IdentityResult passwordResult;

            if (hasPassword)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(gebruiker);

                passwordResult = await userManager.ResetPasswordAsync(
                    gebruiker,
                    token,
                    hasDataWachtwoord);
            }
            else
            {
                passwordResult = await userManager.AddPasswordAsync(
                    gebruiker,
                    hasDataWachtwoord);
            }

            ControleerResultaat(
                passwordResult,
                $"Wachtwoord instellen voor {account.Gebruikersnaam}");

            if (!gebruiker.EmailConfirmed)
            {
                gebruiker.EmailConfirmed = true;

                var updateResult = await userManager.UpdateAsync(gebruiker);

                ControleerResultaat(
                    updateResult,
                    $"E-mailadres bevestigen voor {account.Gebruikersnaam}");
            }

            if (!await userManager.IsInRoleAsync(gebruiker, account.Rol))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    gebruiker,
                    account.Rol);

                ControleerResultaat(
                    roleResult,
                    $"Rol {account.Rol} toewijzen aan {account.Gebruikersnaam}");
            }
        }

        // -------------------------------------------------
        // 3. Developmentaccounts aanmaken/controleren
        // -------------------------------------------------

        async Task<CustomUser> EnsureTestUserAsync(
            string email,
            string password,
            string voornaam,
            string naam,
            string uniekNummer,
            DateOnly? geboortedatum,
            string rol,
            string? id = null,
            int? geslachtId = null)
        {
            var gebruiker = await userManager.FindByEmailAsync(email);

            if (gebruiker == null)
            {
                gebruiker = new CustomUser
                {
                    Id = id ?? Guid.NewGuid().ToString(),

                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,

                    Voornaam = voornaam,
                    Naam = naam,
                    UniekNummer = uniekNummer,
                    Geboortedatum = geboortedatum,
                    GeslachtId = geslachtId,

                    IsActief = true,
                    IsVerwijderd = false
                };

                var createResult = await userManager.CreateAsync(
                    gebruiker,
                    password);

                ControleerResultaat(
                    createResult,
                    $"Testgebruiker {email} aanmaken");
            }
            else
            {
                gebruiker.UserName = email;
                gebruiker.Email = email;
                gebruiker.EmailConfirmed = true;

                gebruiker.Voornaam = voornaam;
                gebruiker.Naam = naam;
                gebruiker.UniekNummer = uniekNummer;
                gebruiker.Geboortedatum = geboortedatum;
                gebruiker.GeslachtId = geslachtId;

                gebruiker.IsActief = true;
                gebruiker.IsVerwijderd = false;

                var updateResult = await userManager.UpdateAsync(gebruiker);

                ControleerResultaat(
                    updateResult,
                    $"Testgebruiker {email} bijwerken");

                var token = await userManager.GeneratePasswordResetTokenAsync(
                    gebruiker);

                var passwordResult = await userManager.ResetPasswordAsync(
                    gebruiker,
                    token,
                    password);

                ControleerResultaat(
                    passwordResult,
                    $"Wachtwoord instellen voor {email}");
            }

            if (!await userManager.IsInRoleAsync(gebruiker, rol))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    gebruiker,
                    rol);

                ControleerResultaat(
                    roleResult,
                    $"Rol {rol} toewijzen aan {email}");
            }

            logger.LogInformation(
                "Development-testaccount gecontroleerd: {Email} ({Role})",
                email,
                rol);

            return gebruiker;
        }

        // Bestaand voorzitteraccount login-klaar maken.
        var bestaandeVoorzitter = await userManager.FindByEmailAsync(
            "voorzitter@zwemclub.example");

        if (bestaandeVoorzitter != null &&
            !await userManager.HasPasswordAsync(bestaandeVoorzitter))
        {
            var result = await userManager.AddPasswordAsync(
                bestaandeVoorzitter,
                "Voorzitter123!");

            ControleerResultaat(
                result,
                "Wachtwoord instellen voor voorzitter@zwemclub.example");
        }

        await EnsureTestUserAsync(
            email: "test.ouder@zwemclub.local",
            password: "TestOuder123!",
            voornaam: "Test",
            naam: "Ouder",
            uniekNummer: "ZC-9901",
            geboortedatum: null,
            rol: "Ouder");

        var inactieveGebruiker = await EnsureTestUserAsync(
            email: "test-inactief@zwemclub.local",
            password: "Test!Inactief2027",
            voornaam: "Test",
            naam: "Inactief",
            uniekNummer: "TEST-INACTIEF-01",
            geboortedatum: new DateOnly(1995, 1, 1),
            rol: "Zwemmer");

        inactieveGebruiker.IsActief = false;

        var inactiveResult = await userManager.UpdateAsync(
            inactieveGebruiker);

        ControleerResultaat(
            inactiveResult,
            "Inactief testaccount instellen");

        await EnsureTestUserAsync(
            email: "test-zwemmer@zwemclub.local",
            password: "Test!Zwemmer2027",
            voornaam: "Test",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-001",
            geboortedatum: new DateOnly(2000, 1, 1),
            rol: "Zwemmer");

        var testTrainer = await EnsureTestUserAsync(
            email: "test-trainer@zwemclub.local",
            password: "Test!Trainer2027",
            voornaam: "Test",
            naam: "Trainer",
            uniekNummer: "TEST-TR-001",
            geboortedatum: new DateOnly(1990, 1, 1),
            rol: "Trainer");

        await EnsureTestUserAsync(
            email: "test-voorzitter@zwemclub.local",
            password: "Test!Voorzitter2027",
            voornaam: "Test",
            naam: "Voorzitter",
            uniekNummer: "TEST-VZ-001",
            geboortedatum: new DateOnly(1985, 1, 1),
            rol: "Voorzitter");

        var ouder = await EnsureTestUserAsync(
            email: "oudertest@outlook.com",
            password: "Test123!",
            voornaam: "Test",
            naam: "Ouder",
            uniekNummer: "TEST-OUDER-16",
            geboortedatum: new DateOnly(1980, 1, 1),
            rol: "Ouder");

        var kind = await EnsureTestUserAsync(
            email: "test-kind-16@kind.zwemclub.local",
            password: "Test!Kind16-2026",
            voornaam: "Test",
            naam: "Zestienjaar",
            uniekNummer: "TEST-16-001",
            geboortedatum: new DateOnly(2010, 1, 1),
            rol: "Kind");

        // -------------------------------------------------
        // 4. Leeftijdsmelding voor testkind resetten
        // -------------------------------------------------

        var bestaandeTestMeldingen = await dbContext.KindLeeftijdMeldingen
            .Where(m =>
                m.KindUserId == kind.Id &&
                m.MijlpaalLeeftijd == 16)
            .ToListAsync();

        if (bestaandeTestMeldingen.Count > 0)
        {
            dbContext.KindLeeftijdMeldingen.RemoveRange(
                bestaandeTestMeldingen);

            await dbContext.SaveChangesAsync();

            logger.LogInformation(
                "16-jaarmeldingen voor het development-testaccount zijn gereset.");
        }

        // -------------------------------------------------
        // 5. Ouder-kindkoppeling controleren
        // -------------------------------------------------

        var bestaatKoppeling = await dbContext.Set<VoogdZwemmer>()
            .AnyAsync(v =>
                v.VoogdId == ouder.Id &&
                v.ZwemmerId == kind.Id);

        if (!bestaatKoppeling)
        {
            dbContext.Set<VoogdZwemmer>().Add(new VoogdZwemmer
            {
                VoogdId = ouder.Id,
                ZwemmerId = kind.Id
            });

            await dbContext.SaveChangesAsync();
        }

        // -------------------------------------------------
        // 6. Trainer-zwemmer testaccounts
        // -------------------------------------------------

        var andereTrainer = await EnsureTestUserAsync(
            email: "test-trainer-andere@zwemclub.local",
            password: "Test!AndereTrainer2027",
            voornaam: "Andere",
            naam: "Trainer",
            uniekNummer: "TEST-TR-002",
            geboortedatum: new DateOnly(1991, 1, 1),
            rol: "Trainer",
            id: "dev-test-trainer-andere");

        var eigenZwemmer = await EnsureTestUserAsync(
            email: "test-zwemmer-eigen@zwemclub.local",
            password: "Test!Eigen2027",
            voornaam: "Eigen",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-EIGEN",
            geboortedatum: new DateOnly(2005, 1, 1),
            rol: "Zwemmer",
            id: "dev-test-zwemmer-eigen",
            geslachtId: 1);

        var beschikbareZwemmer = await EnsureTestUserAsync(
            email: "test-zwemmer-beschikbaar@zwemclub.local",
            password: "Test!Beschikbaar2027",
            voornaam: "Beschikbaar",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-BESCHIKBAAR",
            geboortedatum: new DateOnly(2006, 1, 1),
            rol: "Zwemmer",
            id: "dev-test-zwemmer-beschikbaar");

        var andereZwemmer = await EnsureTestUserAsync(
            email: "test-zwemmer-andere@zwemclub.local",
            password: "Test!Andere2027",
            voornaam: "Andere",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-ANDERE",
            geboortedatum: new DateOnly(2004, 1, 1),
            rol: "Zwemmer",
            id: "dev-test-zwemmer-andere");

        var teVerwijderenZwemmer = await EnsureTestUserAsync(
            email: "test-zwemmer-verwijderen@zwemclub.local",
            password: "Test!Verwijderen2027",
            voornaam: "Verwijderen",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-VERWIJDEREN",
            geboortedatum: new DateOnly(2003, 1, 1),
            rol: "Zwemmer",
            id: "dev-test-zwemmer-verwijderen");

        var statusZwemmer = await EnsureTestUserAsync(
            email: "test-zwemmer-status@zwemclub.local",
            password: "Test!Status2027",
            voornaam: "Status",
            naam: "Zwemmer",
            uniekNummer: "TEST-ZW-STATUS",
            geboortedatum: new DateOnly(2002, 1, 1),
            rol: "Zwemmer",
            id: "dev-test-zwemmer-status");

        // -------------------------------------------------
        // 7. Trainer-groepkoppelingen resetten
        // -------------------------------------------------

        async Task EnsureActiveTrainerLinkAsync(
            string trainerId,
            string zwemmerId,
            bool shouldBelongToTrainer)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var actieveKoppelingen = await dbContext.TrainerGroepen
                .Where(k =>
                    k.ZwemmerId == zwemmerId &&
                    k.DatumVanaf <= today &&
                    (k.DatumTot == null || k.DatumTot > today))
                .ToListAsync();

            if (shouldBelongToTrainer &&
                actieveKoppelingen.Count == 1 &&
                actieveKoppelingen[0].TrainerId == trainerId)
            {
                return;
            }

            foreach (var koppeling in actieveKoppelingen)
            {
                koppeling.DatumTot = today;
            }

            if (shouldBelongToTrainer)
            {
                dbContext.TrainerGroepen.Add(new TrainerGroep
                {
                    TrainerId = trainerId,
                    ZwemmerId = zwemmerId,
                    DatumVanaf = today,
                    DatumTot = null
                });
            }

            await dbContext.SaveChangesAsync();
        }

        // Testtrainer heeft twee gewone groepsleden en twee aparte
        // groepsleden voor de verwijder- en status-tests.
        await EnsureActiveTrainerLinkAsync(
            testTrainer.Id,
            eigenZwemmer.Id,
            shouldBelongToTrainer: true);

        await EnsureActiveTrainerLinkAsync(
            testTrainer.Id,
            teVerwijderenZwemmer.Id,
            shouldBelongToTrainer: true);

        await EnsureActiveTrainerLinkAsync(
            testTrainer.Id,
            statusZwemmer.Id,
            shouldBelongToTrainer: true);

        // Deze zwemmer is bewust niet aan een trainer gekoppeld.
        await EnsureActiveTrainerLinkAsync(
            testTrainer.Id,
            beschikbareZwemmer.Id,
            shouldBelongToTrainer: false);

        // Deze zwemmer behoort aan de andere trainer.
        await EnsureActiveTrainerLinkAsync(
            andereTrainer.Id,
            andereZwemmer.Id,
            shouldBelongToTrainer: true);

        

        logger.LogInformation(
            "Developmentgegevens zijn gecontroleerd. Testtrainer: {TrainerId}",
            testTrainer.Id);

        var bestaandeTestInschrijvingen =
    await dbContext.InschrijvingWedstrijden
        .IgnoreQueryFilters()
        .Where(i =>
            i.TrainerId == testTrainer.Id &&
            i.ZwemmerId == eigenZwemmer.Id &&
            i.WedstrijdReeks.WedstrijdId == 2)
        .ToListAsync();

        foreach (var inschrijving in bestaandeTestInschrijvingen)
        {
            inschrijving.IsVerwijderd = true;
        }

        if (bestaandeTestInschrijvingen.Count > 0)
        {
            await dbContext.SaveChangesAsync();
        }

        // -------------------------------------------------
        // 8. Ontkoppel-kind testaccount aanmaken
        // -------------------------------------------------

        var ontkoppelKind = await EnsureTestUserAsync(
        email: "test-ontkoppel@kind.zwemclub.local",
        password: "Test!Ontkoppel2027",
        voornaam: "Ontkoppel",
        naam: "Testkind",
        uniekNummer: "TEST-OK-001",
        geboortedatum: new DateOnly(2015, 1, 1),
        rol: "Kind",
        id: "dev-test-kind-ontkoppelen");

        ontkoppelKind.PhoneNumber = "0470123456";
        ControleerResultaat(
            await userManager.UpdateAsync(ontkoppelKind),
            "Telefoonnummer voor ontkoppelkind instellen");
    }

    private static void ControleerResultaat(
        IdentityResult result,
        string actie)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"{actie} mislukt: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
