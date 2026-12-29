using Microsoft.AspNetCore.Mvc;
using Zwemclub.Services.ActieveTrainerContext;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.Services.WedstrijdInschrijvingService;
using Zwemclub.ViewModels.Trainer;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Trainer,Voorzitter")]
    public class TrainerController(
    UserManager<CustomUser> userManager,
    ITrainerGroepService trainerGroepService,
    IWedstrijdInschrijvingService wedstrijdInschrijvingService,
    IUnitOfWork unitOfWork,
    IActieveTrainerContext actieveTrainerContext) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var mijnZwemmers =
                await trainerGroepService.GetMijnZwemmersAsync(trainerId);

            var beschikbareZwemmers =
                await trainerGroepService.GetBeschikbareZwemmersAsync();

            var viewModel = new TrainerIndexViewModel
            {
                MijnZwemmers = mijnZwemmers
                    .Where(t => t.Zwemmer != null)
                    .Select(t => t.Zwemmer),

                BeschikbareZwemmers = beschikbareZwemmers
            };

            return View(viewModel);
        }

        // Details van een zwemmer bekijken
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var zwemmer =
                await trainerGroepService.GetZwemmerDetailsAsync(id);

            if (zwemmer == null)
                return NotFound();

            var historiek =
                await trainerGroepService.GetHistoriekAsync(id);

            var vandaag = DateOnly.FromDateTime(DateTime.Today);

            var actieveKoppeling = historiek.FirstOrDefault(t =>
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            var viewModel = new TrainerZwemmerDetailsViewModel
            {
                Zwemmer = zwemmer,
                HeeftDezeTrainer = actieveKoppeling?.TrainerId == trainerId,
                HeeftActieveTrainer = actieveKoppeling != null,
                Historiek = historiek
            };

            return View(viewModel);
        }

        // Een zwemmer toevoegen aan de eigen groep
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toevoegen(string zwemmerId)
        {
            if (string.IsNullOrWhiteSpace(zwemmerId))
                return NotFound();

            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var gelukt = await trainerGroepService
                .VoegZwemmerToeAsync(trainerId, zwemmerId);

            if (!gelukt)
            {
                TempData["Error"] =
                    "De zwemmer kon niet aan je groep worden toegevoegd.";
            }
            else
            {
                TempData["Success"] =
                    "De zwemmer werd succesvol aan je groep toegevoegd.";
            }

            return RedirectToAction(nameof(Details), new { id = zwemmerId });
        }

        // De koppeling met een zwemmer beëindigen
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verwijderen(string zwemmerId)
        {
            if (string.IsNullOrWhiteSpace(zwemmerId))
                return NotFound();

            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var gelukt = await trainerGroepService
                .VerwijderZwemmerAsync(trainerId, zwemmerId);

            if (!gelukt)
            {
                TempData["Error"] =
                    "De zwemmer kon niet uit je groep worden verwijderd.";
            }
            else
            {
                TempData["Success"] =
                    "De koppeling met de zwemmer werd beëindigd.";
            }

            return RedirectToAction(nameof(Details), new { id = zwemmerId });
        }

        // Een zwemmer inactief zetten
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InactiefZetten(string zwemmerId)
        {
            if (string.IsNullOrWhiteSpace(zwemmerId))
                return NotFound();

            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var gelukt = await trainerGroepService
                .ZetZwemmerInactiefAsync(trainerId, zwemmerId);

            if (!gelukt)
            {
                TempData["Error"] =
                    "De zwemmer kon niet inactief worden gezet. Controleer of deze zwemmer tot je groep behoort.";
            }
            else
            {
                TempData["Success"] =
                    "De zwemmer werd inactief gezet.";
            }

            return RedirectToAction(nameof(Details), new { id = zwemmerId });
        }


        // ==========================================
        // WEDSTRIJDEN OVERZICHT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Wedstrijden()
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var wedstrijden =
                await unitOfWork.Wedstrijden.GetOpenVoorInschrijvingAsync();

            var viewModel = new TrainerWedstrijdenViewModel
            {
                Wedstrijden = wedstrijden
                    .Where(w => !w.IsVerwijderd)
                    .OrderBy(w => w.Datum)
                    .ToList()
            };

            return View(viewModel);
        }

        // ==========================================
        // ZWEMMERS INSCHRIJVEN
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Inschrijven(
            int id,
            int? reeksId)
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var wedstrijd =
                await unitOfWork.Wedstrijden.GetWithReeksenAsync(id);

            if (wedstrijd == null || wedstrijd.IsVerwijderd)
                return NotFound();

            if (wedstrijd.DeadlineInschrijven < DateTime.Now)
            {
                TempData["Error"] =
                    "De inschrijvingsdeadline voor deze wedstrijd is verstreken.";

                return RedirectToAction(nameof(Wedstrijden));
            }

            var reeksen =
                (await unitOfWork.WedstrijdReeksen
                    .GetByWedstrijdAsync(id))
                .Where(r => !r.IsVerwijderd)
                .ToList();

            var reeksViewModels = new List<TrainerWedstrijdReeksViewModel>();

            foreach (var reeks in reeksen)
            {
                var aantal =
                    await unitOfWork.WedstrijdReeksen
                        .GetAantalInschrijvingenAsync(reeks.Id);

                reeksViewModels.Add(new TrainerWedstrijdReeksViewModel
                {
                    Id = reeks.Id,
                    ReeksNaam = reeks.ReeksType?.Naam ?? "Onbekende reeks",
                    Geslacht = reeks.Geslacht?.Naam ?? "Onbekend",
                    Startuur = reeks.Startuur,
                    MaxAantalInschrijvingen = reeks.MaxAantalInschrijvingen,
                    AantalInschrijvingen = aantal
                });
            }

            var viewModel = new TrainerWedstrijdInschrijvingViewModel
            {
                Wedstrijd = wedstrijd,
                Reeksen = reeksViewModels,
                GeselecteerdeReeksId = reeksId
            };

            if (reeksId.HasValue)
            {
                var geselecteerdeReeks =
                    reeksen.FirstOrDefault(r => r.Id == reeksId.Value);

                if (geselecteerdeReeks == null)
                    return NotFound();

                var actieveZwemmers =
                    await unitOfWork.TrainerGroepen
                        .GetActieveZwemmersAsync(trainerId);

                var beschikbareZwemmers =
                    new List<TrainerZwemmerSelectieViewModel>();

                foreach (var koppeling in actieveZwemmers)
                {
                    var zwemmer = koppeling.Zwemmer;

                    if (zwemmer == null || !zwemmer.IsActief)
                        continue;

                    // Alleen zwemmers met hetzelfde geslacht als de reeks tonen.
                    if (zwemmer.GeslachtId != geselecteerdeReeks.GeslachtId)
                        continue;

                    // Controleer of de zwemmer al ingeschreven is.
                    var bestaat =
                        await unitOfWork.InschrijvingWedstrijden
                            .BestaatAsync(zwemmer.Id, reeksId.Value);

                    if (bestaat)
                        continue;

                    beschikbareZwemmers.Add(new TrainerZwemmerSelectieViewModel
                    {
                        Id = zwemmer.Id,
                        Naam = zwemmer.Naam ?? string.Empty,
                        Voornaam = zwemmer.Voornaam ?? string.Empty,
                        UniekNummer = zwemmer.UniekNummer
                    });
                }

                viewModel.Zwemmers = beschikbareZwemmers
                    .DistinctBy(z => z.Id)
                    .OrderBy(z => z.Naam)
                    .ThenBy(z => z.Voornaam)
                    .ToList();
            }

            return View(viewModel);
        }

        // ==========================================
        // GESELECTEERDE ZWEMMERS REGISTREREN
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistreerZwemmers(
            int wedstrijdReeksId,
            List<string> zwemmerIds)
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var reeks =
                await unitOfWork.WedstrijdReeksen
                    .GetByIdAsync(wedstrijdReeksId);

            if (reeks == null)
                return NotFound();

            try
            {
                await wedstrijdInschrijvingService.RegistreerZwemmersAsync(
                    trainerId,
                    wedstrijdReeksId,
                    zwemmerIds);

                TempData["Success"] =
                    "De geselecteerde zwemmers werden succesvol ingeschreven.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Inschrijven),
                new
                {
                    id = reeks.WedstrijdId,
                    reeksId = wedstrijdReeksId
                });
        }

        // ==========================================
        // MIJN WEDSTRIJDINSCHRIJVINGEN
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> MijnInschrijvingen()
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var inschrijvingen =
                await unitOfWork.InschrijvingWedstrijden
                    .GetByTrainerAsync(trainerId);

            var viewModel = new TrainerMijnInschrijvingenViewModel
            {
                Inschrijvingen = inschrijvingen
                    .Where(i => !i.IsVerwijderd)
                    .Select(i => new TrainerInschrijvingItemViewModel
                    {
                        Id = i.Id,

                        ZwemmerNaam =
                            $"{i.Zwemmer?.Voornaam} {i.Zwemmer?.Naam}",

                        WedstrijdNaam =
                            i.WedstrijdReeks?.Wedstrijd?.Naam ?? "Onbekend",

                        ReeksNaam =
                            i.WedstrijdReeks?.ReeksType?.Naam ?? "Onbekend",

                        WedstrijdDatum =
                            i.WedstrijdReeks?.Wedstrijd?.Datum ?? default,

                        Startuur =
                            i.WedstrijdReeks?.Startuur ?? string.Empty,

                        DatumInschrijving = i.DatumInschrijving,
                        DatumDefinitief = i.DatumDefinitief,
                        DatumAnnulatie = i.DatumAnnulatie,
                        RedenAnnulatie = i.RedenAnnulatie
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        // ==========================================
        // INSCHRIJVING DEFINITIEF BEVESTIGEN
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bevestig(int id)
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid();

            var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            try
            {
                await wedstrijdInschrijvingService
                    .BevestigInschrijvingAsync(trainerId, id);

                TempData["Success"] =
                    "De inschrijving werd definitief bevestigd.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(MijnInschrijvingen));
        }

        // ==========================================
        // INSCHRIJVING ANNULEREN
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActiefZetten(string zwemmerId)
        {
            if (string.IsNullOrWhiteSpace(zwemmerId))
                return NotFound();

            var actieveTrainer = await actieveTrainerContext.GetAsync();

if (actieveTrainer == null)
    return Forbid();

var trainerId = actieveTrainer.TrainerId;

            if (trainerId == null)
                return Forbid();

            var gelukt = await trainerGroepService
                .ZetZwemmerActiefAsync(trainerId, zwemmerId);

            if (!gelukt)
            {
                TempData["Error"] =
                    "De zwemmer kon niet opnieuw actief worden gezet.";
            }
            else
            {
                TempData["Success"] =
                    "De zwemmer werd opnieuw actief gezet.";
            }

            return RedirectToAction(nameof(Details), new { id = zwemmerId });
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var actieveTrainer = await actieveTrainerContext.GetAsync();

            if (actieveTrainer == null)
                return Forbid(); ;
            return View();
        }
    }
}
