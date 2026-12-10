
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zwemclub.Models;
using Zwemclub.Services.WedstrijdResultaatService;
using Zwemclub.ViewModels.WedstrijdResultaten;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Trainer,Voorzitter")]
    public class WedstrijdResultatenController(
        UserManager<CustomUser> userManager,
        IWedstrijdResultaatService resultaatService
    ) : Controller
    {
        // --------------------------------------------------
        // 1. Afgelopen wedstrijden
        // --------------------------------------------------

        public async Task<IActionResult> Index()
        {
            var wedstrijden =
                await resultaatService.GetAfgelopenWedstrijdenAsync();

            return View(wedstrijden);
        }

        // --------------------------------------------------
        // 2. Wedstrijdreeksen van een wedstrijd
        // --------------------------------------------------

        public async Task<IActionResult> Reeksen(int wedstrijdId)
        {
            try
            {
                var reeksen =
                    await resultaatService.GetReeksenAsync(wedstrijdId);

                ViewBag.WedstrijdId = wedstrijdId;

                return View(reeksen);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Fout"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // --------------------------------------------------
        // 3. Resultaten invoeren - GET
        // --------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> Invoeren(int reeksId)
        {
            var trainerId = userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(trainerId))
                return Forbid();

            try
            {
                var model =
                    await resultaatService.GetResultatenInvoerAsync(
                        reeksId,
                        trainerId);

                if (model.Resultaten.Count == 0)
                {
                    TempData["Fout"] =
                        "Er zijn geen definitief ingeschreven zwemmers uit jouw groep voor deze reeks.";

                    return RedirectToAction(
                        nameof(Reeksen),
                        new { wedstrijdId = model.WedstrijdId });
                }

                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Fout"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // --------------------------------------------------
        // 4. Resultaten opslaan - POST
        // --------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> Opslaan(
            WedstrijdResultatenViewModel model)
        {
            var trainerId = userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(trainerId))
                return Forbid();

            if (!ModelState.IsValid)
            {
                await HerlaadInvoerModelAsync(model, trainerId);

                return View("Invoeren", model);
            }

            try
            {
                await resultaatService.OpslaanResultatenAsync(
                    model,
                    trainerId);

                TempData["Succes"] =
                    "De wedstrijdresultaten werden succesvol opgeslagen.";

                return RedirectToAction(
                    nameof(Invoeren),
                    new { reeksId = model.WedstrijdReeksId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await HerlaadInvoerModelAsync(model, trainerId);

                return View("Invoeren", model);
            }
        }

        // --------------------------------------------------
        // Hulpmethode: invoermodel opnieuw laden
        // --------------------------------------------------

        private async Task HerlaadInvoerModelAsync(
            WedstrijdResultatenViewModel model,
            string trainerId)
        {
            var ingevoerdeResultaten = model.Resultaten
            .GroupBy(r => r.InschrijvingWedstrijdId)
            .ToDictionary(
                 g => g.Key,
                 g => g.First());

            var nieuwModel =
                await resultaatService.GetResultatenInvoerAsync(
                    model.WedstrijdReeksId,
                    trainerId);

            foreach (var resultaat in nieuwModel.Resultaten)
            {
                if (ingevoerdeResultaten.TryGetValue(
                    resultaat.InschrijvingWedstrijdId,
                    out var invoer))
                {
                    resultaat.BehaaldeTijd = invoer.BehaaldeTijd;
                    resultaat.BehaaldePlaats = invoer.BehaaldePlaats;
                }
            }

            model.WedstrijdId = nieuwModel.WedstrijdId;
            model.WedstrijdNaam = nieuwModel.WedstrijdNaam;
            model.ReeksNaam = nieuwModel.ReeksNaam;
            model.Resultaten = nieuwModel.Resultaten;
        }
    }
}

