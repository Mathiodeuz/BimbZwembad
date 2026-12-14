
using System.Globalization;
using Zwemclub.Data;
using Zwemclub.Models;
using Zwemclub.ViewModels.WedstrijdResultaten;

namespace Zwemclub.Services.WedstrijdResultaatService
{
    public class WedstrijdResultaatService(
        IUnitOfWork unitOfWork) : IWedstrijdResultaatService
    {
        // --------------------------------------------------
        // 1. Afgelopen wedstrijden ophalen
        // --------------------------------------------------

        public async Task<List<Wedstrijd>> GetAfgelopenWedstrijdenAsync()
        {
            var vandaag = DateOnly.FromDateTime(DateTime.Today);

            var wedstrijden =
                await unitOfWork.Wedstrijden.GetAlleWedstrijdenAsync();

            return wedstrijden
                .Where(w =>
                    !w.IsVerwijderd &&
                    w.Datum <= vandaag)
                .OrderByDescending(w => w.Datum)
                .ToList();
        }

        // --------------------------------------------------
        // 2. Wedstrijdreeksen ophalen
        // --------------------------------------------------

        public async Task<List<WedstrijdReeks>> GetReeksenAsync(
            int wedstrijdId)
        {
            var wedstrijd =
                await unitOfWork.Wedstrijden.GetWithReeksenAsync(
                    wedstrijdId);

            if (wedstrijd == null ||
                wedstrijd.IsVerwijderd ||
                wedstrijd.Datum > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new InvalidOperationException(
                    "Deze wedstrijd is niet beschikbaar voor resultaatinvoer.");
            }

            var reeksen =
                await unitOfWork.WedstrijdReeksen
                    .GetByWedstrijdAsync(wedstrijdId);

            var actieveReeksen = reeksen
            .Where(r => !r.IsVerwijderd)
            .ToList();

            // Zorg ervoor dat de wedstrijddatum beschikbaar is in de view.
            foreach (var reeks in actieveReeksen)
            {
                reeks.Wedstrijd = wedstrijd;
            }

            return actieveReeksen;
        }

        // --------------------------------------------------
        // 3. Deelnemers en bestaande resultaten ophalen
        // --------------------------------------------------

        public async Task<WedstrijdResultatenViewModel>
            GetResultatenInvoerAsync(
                int wedstrijdReeksId,
                string trainerId)
        {
            if (string.IsNullOrWhiteSpace(trainerId))
                throw new InvalidOperationException(
                    "Geen geldige trainer gevonden.");

            var (wedstrijd, reeks) =
                await GetWedstrijdEnReeksAsync(wedstrijdReeksId);

            var inschrijvingen =
                await unitOfWork.InschrijvingWedstrijden
                    .GetDefinitieveByReeksEnTrainerAsync(
                        wedstrijdReeksId,
                        trainerId);

            return new WedstrijdResultatenViewModel
            {
                WedstrijdId = wedstrijd.Id,
                WedstrijdReeksId = reeks.Id,
                WedstrijdNaam = wedstrijd.Naam,
                ReeksNaam = reeks.ReeksType?.Naam ?? string.Empty,

                Resultaten = inschrijvingen.Select(i =>
                    new ResultaatInvoerViewModel
                    {
                        InschrijvingWedstrijdId = i.Id,

                        ZwemmerNaam =
                            $"{i.Zwemmer.Voornaam} {i.Zwemmer.Naam}",

                        BehaaldeTijd = i.BehaaldeTijd ?? string.Empty,

                        BehaaldePlaats = i.BehaaldePlaats ?? string.Empty
                    }).ToList()
            };
        }

        // --------------------------------------------------
        // 4. Resultaten opslaan
        // --------------------------------------------------

        public async Task OpslaanResultatenAsync(
            WedstrijdResultatenViewModel model,
            string trainerId)
        {
            if (string.IsNullOrWhiteSpace(trainerId))
                throw new InvalidOperationException(
                    "Geen geldige trainer gevonden.");

            if (model.Resultaten == null ||
                model.Resultaten.Count == 0)
            {
                throw new InvalidOperationException(
                    "Er zijn geen resultaten om op te slaan.");
            }

            // Controleer of de wedstrijd en reeks geldig zijn.
            await GetWedstrijdEnReeksAsync(model.WedstrijdReeksId);

            // Haal uitsluitend de definitieve inschrijvingen
            // van deze trainer op.
            var inschrijvingen =
                (await unitOfWork.InschrijvingWedstrijden
                    .GetDefinitieveByReeksEnTrainerAsync(
                        model.WedstrijdReeksId,
                        trainerId))
                .ToList();

            if (inschrijvingen.Count == 0)
                throw new InvalidOperationException(
                    "Er zijn geen definitieve inschrijvingen gevonden.");

            // Controleer of alle opgegeven inschrijvingen uniek zijn.
            var opgegevenIds = model.Resultaten
                .Select(r => r.InschrijvingWedstrijdId)
                .ToList();

            if (opgegevenIds.Distinct().Count() != opgegevenIds.Count)
                throw new InvalidOperationException(
                    "Een inschrijving werd meerdere keren opgegeven.");

            // Voorkom dat iemand via aangepaste POST-data
            // resultaten van andere zwemmers kan wijzigen.
            if (opgegevenIds.Count != inschrijvingen.Count ||
                !opgegevenIds.ToHashSet()
                    .SetEquals(inschrijvingen.Select(i => i.Id)))
            {
                throw new InvalidOperationException(
                    "De opgegeven resultaten komen niet overeen met de inschrijvingen van deze trainer.");
            }

            foreach (var resultaat in model.Resultaten)
            {
                var inschrijving = inschrijvingen
                    .First(i =>
                        i.Id == resultaat.InschrijvingWedstrijdId);

                // Tijd valideren.
                if (!ProbeerTijdTeParsen(
                    resultaat.BehaaldeTijd,
                    out var genormaliseerdeTijd))
                {
                    throw new InvalidOperationException(
                        $"Ongeldige tijd voor {inschrijving.Zwemmer.Voornaam} {inschrijving.Zwemmer.Naam}. " +
                        "Gebruik bijvoorbeeld 32.45 of 1:02.45.");
                }

                // Eindplaats valideren.
                if (!int.TryParse(
                    resultaat.BehaaldePlaats,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var plaats) ||
                    plaats <= 0)
                {
                    throw new InvalidOperationException(
                        $"Ongeldige eindplaats voor {inschrijving.Zwemmer.Voornaam} {inschrijving.Zwemmer.Naam}. " +
                        "De eindplaats moet een positief geheel getal zijn.");
                }

                inschrijving.BehaaldeTijd = genormaliseerdeTijd;

                inschrijving.BehaaldePlaats =
                    plaats.ToString(CultureInfo.InvariantCulture);

                unitOfWork.InschrijvingWedstrijden.Update(inschrijving);
            }

            await unitOfWork.SaveChangesAsync();
        }

        // --------------------------------------------------
        // Hulpmethoden
        // --------------------------------------------------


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

            var reeks = reeksen
                .FirstOrDefault(r =>
                    r.Id == wedstrijdReeksId &&
                    !r.IsVerwijderd);

            if (reeks == null)
                throw new InvalidOperationException(
                    "De wedstrijdreeks behoort niet tot deze wedstrijd.");

            // Controleer of het startuur geldig is.
            if (!TimeOnly.TryParse(
                reeks.Startuur,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var startUur))
            {
                throw new InvalidOperationException(
                    "Het startuur van deze wedstrijdreeks is ongeldig.");
            }

            // Combineer wedstrijddatum en startuur.
            var startMoment = wedstrijd.Datum.ToDateTime(startUur);

            // Resultaten zijn beschikbaar vanaf het startuur.
            if (DateTime.Now < startMoment)
            {
                throw new InvalidOperationException(
                    $"Resultaten invoeren is pas mogelijk vanaf {startUur:HH:mm}.");
            }

            return (wedstrijd, reeks);
        }


        private static bool ProbeerTijdTeParsen(
            string? invoer,
            out string genormaliseerdeTijd)
        {
            genormaliseerdeTijd = string.Empty;

            if (string.IsNullOrWhiteSpace(invoer))
                return false;

            var tijd = invoer.Trim().Replace(',', '.');

            string[] formaten =
            [
                @"s\.ff",
                @"ss\.ff",
                @"m\:ss\.ff",
                @"mm\:ss\.ff",
                @"h\:mm\:ss\.ff",
                @"hh\:mm\:ss\.ff",
                @"s\.fff",
                @"ss\.fff",
                @"m\:ss\.fff",
                @"mm\:ss\.fff",
                @"h\:mm\:ss\.fff",
                @"hh\:mm\:ss\.fff",
                @"s",
                @"ss",
                @"m\:ss",
                @"mm\:ss",
                @"h\:mm\:ss",
                @"hh\:mm\:ss"
            ];

            if (!TimeSpan.TryParseExact(
                tijd,
                formaten,
                CultureInfo.InvariantCulture,
                TimeSpanStyles.None,
                out var resultaat) ||
                resultaat <= TimeSpan.Zero)
            {
                return false;
            }

            genormaliseerdeTijd = tijd;

            return true;
        }
    }
}
