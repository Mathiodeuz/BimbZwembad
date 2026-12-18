using Microsoft.AspNetCore.Identity;
using System.Text;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.Services.TrainerMeldingService;

namespace Zwemclub.Services.TrainerMeldingService
{
    public class TrainerMeldingService(
        IUnitOfWork unitOfWork,
        ITrainerGroepService trainerGroepService,
        UserManager<CustomUser> userManager,
        IEmailService emailService,
        ILogger<TrainerMeldingService> logger) : ITrainerMeldingService
    {
        public async Task VerstuurWekelijksOverzichtNietGekoppeldeZwemmersAsync(CancellationToken cancellationToken = default)
        {
            var nietGekoppeldeZwemmers = (await trainerGroepService.GetBeschikbareZwemmersAsync())
                .Where(z => z.IsVerwijderd != true && z.IsActief)
                .ToList();

            var alleGebruikers = (await unitOfWork.Gebruikers.GetAllAsync())
                .Where(g => g.IsVerwijderd != true && g.IsActief)
                .ToList();

            var trainerEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var gebruiker in alleGebruikers)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var rollen = await userManager.GetRolesAsync(gebruiker);
                if (rollen.Contains("Trainer") &&
                    !string.IsNullOrWhiteSpace(gebruiker.Email) &&
                    !gebruiker.Email.EndsWith("@kind.zwemclub.local", StringComparison.OrdinalIgnoreCase))
                {
                    trainerEmails.Add(gebruiker.Email);
                }
            }

            if (trainerEmails.Count == 0 || nietGekoppeldeZwemmers.Count == 0)
            {
                logger.LogInformation(
                    "Geen wekelijkse trainer-mail verzonden (trainers met e-mail: {TrainerCount}, niet-gekoppelde zwemmers: {ZwemmerCount}).",
                    trainerEmails.Count,
                    nietGekoppeldeZwemmers.Count);
                return;
            }

            var zwemmersLijst = MaakZwemmersOverzicht(nietGekoppeldeZwemmers);

            foreach (var email in trainerEmails)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await emailService.SendTemplateEmailAsync(
                        sjabloonNaam: "NietGekoppeldeZwemmersWeekoverzicht",
                        ontvanger: email,
                        vervangingen: new Dictionary<string, string>
                        {
                            ["AantalZwemmers"] = nietGekoppeldeZwemmers.Count.ToString(),
                            ["ZwemmersLijst"] = zwemmersLijst
                        });

                    logger.LogInformation(
                        "Wekelijks overzicht verstuurd naar trainer {Email}.",
                        email);
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Kon het wekelijkse overzicht niet versturen naar trainer {Email}.",
                        email);
                }
            }
        }

        private static string MaakZwemmersOverzicht(IEnumerable<CustomUser> zwemmers)
        {
            var sb = new StringBuilder();

            foreach (var zwemmer in zwemmers.OrderBy(z => z.Naam).ThenBy(z => z.Voornaam))
            {
                var naam = $"{zwemmer.Voornaam} {zwemmer.Naam}".Trim();
                var nummer = string.IsNullOrWhiteSpace(zwemmer.UniekNummer) ? "Geen nummer" : zwemmer.UniekNummer;
                var geboortedatum = zwemmer.Geboortedatum.HasValue
                    ? zwemmer.Geboortedatum.Value.ToString("dd-MM-yyyy")
                    : "Onbekend";

                sb.AppendLine($"- {naam} ({nummer}) — Geboortedatum: {geboortedatum}");
            }

            return sb.ToString();
        }
    }
}