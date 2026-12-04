using Microsoft.AspNetCore.Mvc;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.ViewModels.Trainer;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerController(UserManager<CustomUser> userManager, ITrainerGroepService trainerGroepService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var trainerId = userManager.GetUserId(User);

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

            var trainerId = userManager.GetUserId(User);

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

            var trainerId = userManager.GetUserId(User);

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

            var trainerId = userManager.GetUserId(User);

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

            var trainerId = userManager.GetUserId(User);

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
    }
}
