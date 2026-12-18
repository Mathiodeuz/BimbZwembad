using Zwemclub.Services.EmailService;

namespace Zwemclub.Services.WedstrijdInschrijvingService
{
    public class WedstrijdInschrijvingService(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        UserManager<CustomUser> userManager,
        ILogger<WedstrijdInschrijvingService> logger)
        : IWedstrijdInschrijvingService
    {
        // These names must match the Naam values of your Mail templates.
        private const string MailInschrijving = "InschrijvingWedstrijd";
        private const string MailDefinitief = "InschrijvingWedstrijdDefinitief";
        private const string InschrijvingWedstrijdVoogd = "InschrijvingWedstrijdVoogd";
        private const string InschrijvingWedstrijdDefinitiefVoogd = "InschrijvingWedstrijdDefinitiefVoogd";

        // --------------------------------------------------
        // 1. Zwemmers inschrijven
        // --------------------------------------------------

        public async Task RegistreerZwemmersAsync(
            string trainerId,
            int wedstrijdReeksId,
            IEnumerable<string> zwemmerIds)
        {
            if (string.IsNullOrWhiteSpace(trainerId))
                throw new InvalidOperationException("Geen geldige trainer gevonden.");

            var ids = zwemmerIds?
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList() ?? [];

            if (ids.Count == 0)
                throw new InvalidOperationException("Selecteer minstens één zwemmer.");

            var (wedstrijd, reeks) =
                await GetWedstrijdEnReeksAsync(wedstrijdReeksId);

            if (wedstrijd.DeadlineInschrijven < DateTime.Now)
                throw new InvalidOperationException(
                    "De deadline voor deze wedstrijd is verstreken.");

            // Controleer alle zwemmers voordat we iets opslaan.
            var zwemmers = new List<CustomUser>();

            foreach (var zwemmerId in ids)
            {
                var koppeling =
                    await unitOfWork.TrainerGroepen
                        .GetActieveKoppelingAsync(trainerId, zwemmerId);

                if (koppeling == null)
                    throw new InvalidOperationException(
                        "Je kunt alleen zwemmers uit je eigen actieve groep inschrijven.");

                var zwemmer =
                    await userManager.FindByIdAsync(zwemmerId);

                if (zwemmer == null ||
                    !zwemmer.IsActief ||
                    zwemmer.IsVerwijderd == true)
                {
                    throw new InvalidOperationException(
                        "Een geselecteerde zwemmer bestaat niet of is niet actief.");
                }

                if (zwemmer.GeslachtId != reeks.GeslachtId)
                {
                    throw new InvalidOperationException(
                        $"Zwemmer {zwemmer.Voornaam} {zwemmer.Naam} " +
                        "kan niet deelnemen aan deze reeks omdat het geslacht niet overeenkomt.");
                }

                var bestaat =
                    await unitOfWork.InschrijvingWedstrijden
                        .BestaatAsync(zwemmerId, wedstrijdReeksId);

                if (bestaat)
                    throw new InvalidOperationException(
                        $"{zwemmer.Voornaam} {zwemmer.Naam} is al ingeschreven voor deze reeks.");

                zwemmers.Add(zwemmer);
            }

            // Controleer de beschikbare capaciteit.
            var aantalInschrijvingen =
                await unitOfWork.WedstrijdReeksen
                    .GetAantalInschrijvingenAsync(wedstrijdReeksId);

            if (aantalInschrijvingen + zwemmers.Count >
                reeks.MaxAantalInschrijvingen)
            {
                throw new InvalidOperationException(
                    "Er zijn onvoldoende vrije plaatsen beschikbaar in deze reeks.");
            }

            // Maak de inschrijvingen aan.
            

            foreach (var zwemmer in zwemmers)
            {
                var inschrijving = new InschrijvingWedstrijd
                {
                    ZwemmerId = zwemmer.Id,
                    WedstrijdReeksId = wedstrijdReeksId,
                    TrainerId = trainerId,
                    DatumInschrijving = DateTime.Now,
                    DatumAnnulatie = null,
                    RedenAnnulatie = null,
                    DatumDefinitief = null,
                    IsVerwijderd = false
                };

                await unitOfWork.InschrijvingWedstrijden.AddAsync(inschrijving);
                
            }

            // Eerst opslaan, daarna e-mails versturen.
            await unitOfWork.SaveChangesAsync();

            foreach (var zwemmer in zwemmers)
            {
                var vervangingen =
                    MaakMailVervangingen(zwemmer, wedstrijd, reeks);

                // E-mail naar de zwemmer.
                await VerstuurMailVeiligAsync(
                    MailInschrijving,
                    zwemmer,
                    vervangingen);

                // E-mail naar alle gekoppelde voogden.
                var voogden =
                    await unitOfWork.VoogdZwemmers
                        .GetVoogdenAsync(zwemmer.Id);

                foreach (var koppeling in voogden)
                {
                    if (koppeling.Voogd == null ||
                        koppeling.Voogd.IsVerwijderd == true)
                        continue;

                    var voogdVervangingen =
                        MaakMailVervangingen(
                            zwemmer,
                            wedstrijd,
                            reeks,
                            koppeling.Voogd);

                    await VerstuurMailVeiligAsync(
                        InschrijvingWedstrijdVoogd,
                        koppeling.Voogd,
                        voogdVervangingen);
                }
            }
        }

        // --------------------------------------------------
        // 2. Inschrijving definitief bevestigen
        // --------------------------------------------------

        public async Task BevestigInschrijvingAsync(
            string trainerId,
            int inschrijvingId)
        {
            var inschrijving =
                await unitOfWork.InschrijvingWedstrijden
                    .GetByIdAsync(inschrijvingId);

            if (inschrijving == null || inschrijving.IsVerwijderd)
                throw new InvalidOperationException(
                    "De inschrijving werd niet gevonden.");

            ControleerEigenaarschap(inschrijving, trainerId);

            await ControleerActieveGroepskoppelingAsync(
                trainerId,
                inschrijving.ZwemmerId);

            if (inschrijving.DatumAnnulatie != null)
                throw new InvalidOperationException(
                    "Een geannuleerde inschrijving kan niet bevestigd worden.");

            if (inschrijving.DatumDefinitief != null)
                throw new InvalidOperationException(
                    "Deze inschrijving is al definitief bevestigd.");

            var zwemmer =
                await userManager.FindByIdAsync(inschrijving.ZwemmerId);

            if (zwemmer == null)
                throw new InvalidOperationException(
                    "De zwemmer werd niet gevonden.");

            var (wedstrijd, reeks) =
                await GetWedstrijdEnReeksAsync(inschrijving.WedstrijdReeksId);

            inschrijving.DatumDefinitief = DateTime.Now;

            unitOfWork.InschrijvingWedstrijden.Update(inschrijving);

            await unitOfWork.SaveChangesAsync();

            var vervangingen =
                MaakMailVervangingen(zwemmer, wedstrijd, reeks);

            // E-mail naar de zwemmer.
            await VerstuurMailVeiligAsync(
                MailDefinitief,
                zwemmer,
                vervangingen);

            // E-mail naar alle gekoppelde voogden.
            var voogden =
                await unitOfWork.VoogdZwemmers
                    .GetVoogdenAsync(zwemmer.Id);

            foreach (var koppeling in voogden)
            {
                if (koppeling.Voogd == null ||
                    koppeling.Voogd.IsVerwijderd == true)
                    continue;

                var voogdVervangingen =
                MaakMailVervangingen(
                    zwemmer,
                    wedstrijd,
                    reeks,
                koppeling.Voogd);

                await VerstuurMailVeiligAsync(
                    InschrijvingWedstrijdDefinitiefVoogd,
                    koppeling.Voogd,
                    voogdVervangingen);
            }
        }

        // --------------------------------------------------
        // 3. Inschrijving annuleren
        // --------------------------------------------------

        public async Task AnnuleerInschrijvingAsync(
            string trainerId,
            int inschrijvingId,
            string reden)
        {
            if (string.IsNullOrWhiteSpace(reden))
                throw new InvalidOperationException(
                    "Geef een reden op voor de annulatie.");

            reden = reden.Trim();

            if (reden.Length > 256)
                throw new InvalidOperationException(
                    "De annulatiereden mag maximaal 256 tekens bevatten.");

            var inschrijving =
                await unitOfWork.InschrijvingWedstrijden
                    .GetByIdAsync(inschrijvingId);

            if (inschrijving == null || inschrijving.IsVerwijderd)
                throw new InvalidOperationException(
                    "De inschrijving werd niet gevonden.");

            ControleerEigenaarschap(inschrijving, trainerId);

            await ControleerActieveGroepskoppelingAsync(
                trainerId,
                inschrijving.ZwemmerId);

            if (inschrijving.DatumAnnulatie != null)
                throw new InvalidOperationException(
                    "Deze inschrijving is al geannuleerd.");

            inschrijving.DatumAnnulatie = DateTime.Now;
            inschrijving.RedenAnnulatie = reden;

            unitOfWork.InschrijvingWedstrijden.Update(inschrijving);

            await unitOfWork.SaveChangesAsync();
        }

        // --------------------------------------------------
        // Hulpmethoden
        // --------------------------------------------------

        private static void ControleerEigenaarschap(
            InschrijvingWedstrijd inschrijving,
            string trainerId)
        {
            if (string.IsNullOrWhiteSpace(trainerId) ||
                inschrijving.TrainerId != trainerId)
            {
                throw new InvalidOperationException(
                    "Je hebt geen toegang tot deze inschrijving.");
            }
        }

        private async Task ControleerActieveGroepskoppelingAsync(
            string trainerId,
            string zwemmerId)
        {
            var koppeling =
                await unitOfWork.TrainerGroepen
                    .GetActieveKoppelingAsync(trainerId, zwemmerId);

            if (koppeling == null)
                throw new InvalidOperationException(
                    "Je kunt alleen inschrijvingen beheren van zwemmers uit je eigen actieve groep.");
        }

        private async Task<(Wedstrijd Wedstrijd, WedstrijdReeks Reeks)>
            GetWedstrijdEnReeksAsync(int wedstrijdReeksId)
        {
            var basisReeks =
                await unitOfWork.WedstrijdReeksen
                    .GetByIdAsync(wedstrijdReeksId);

            if (basisReeks == null || basisReeks.IsVerwijderd)
                throw new InvalidOperationException(
                    "De wedstrijdreeks werd niet gevonden.");

            var wedstrijd =
                await unitOfWork.Wedstrijden
                    .GetWithReeksenAsync(basisReeks.WedstrijdId);

            if (wedstrijd == null || wedstrijd.IsVerwijderd)
                throw new InvalidOperationException(
                    "De wedstrijd werd niet gevonden.");

            var reeksen =
                await unitOfWork.WedstrijdReeksen
                    .GetByWedstrijdAsync(wedstrijd.Id);

            var reeks =
                reeksen.FirstOrDefault(r => r.Id == wedstrijdReeksId);

            if (reeks == null || reeks.IsVerwijderd)
                throw new InvalidOperationException(
                    "De wedstrijdreeks is niet beschikbaar.");

            return (wedstrijd, reeks);
        }

        private static IReadOnlyDictionary<string, string>
            MaakMailVervangingen(
                CustomUser zwemmer,
                Wedstrijd wedstrijd,
                WedstrijdReeks reeks,
                CustomUser? ontvanger = null)
        {
            var locatie = wedstrijd.Plaats == null
                ? string.Empty
                : $"{wedstrijd.Plaats.Naam} ({wedstrijd.Plaats.Gemeente})";

            return new Dictionary<string, string>
            {
                ["Voornaam"] = ontvanger?.Voornaam ?? zwemmer.Voornaam ?? string.Empty,
                ["WedstrijdNaam"] = wedstrijd.Naam,
                ["ReeksNaam"] = reeks.ReeksType?.Naam ?? string.Empty,
                ["DatumWedstrijd"] = wedstrijd.Datum.ToString("dd/MM/yyyy"),
                ["Startuur"] = reeks.Startuur,
                ["Locatie"] = locatie
            };
        }

        private async Task VerstuurMailVeiligAsync(
            string sjabloonNaam,
            CustomUser ontvanger,
            IReadOnlyDictionary<string, string> vervangingen)
        {
            if (string.IsNullOrWhiteSpace(ontvanger.Email))
            {
                logger.LogWarning(
                    "Geen e-mailadres beschikbaar voor gebruiker {UserId}.",
                    ontvanger.Id);

                return;
            }

            try
            {
                await emailService.SendTemplateEmailAsync(
                    sjabloonNaam,
                    ontvanger.Email,
                    vervangingen);
            }
            catch (Exception exception)
            {
                // De inschrijving blijft opgeslagen als een e-mail mislukt.
                logger.LogError(
                    exception,
                    "Versturen van e-mailsjabloon {Sjabloon} naar {Email} is mislukt.",
                    sjabloonNaam,
                    ontvanger.Email);
            }
        }
    }
}
