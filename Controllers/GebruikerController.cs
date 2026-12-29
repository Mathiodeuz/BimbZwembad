using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;
using Zwemclub.Services.GebruikerVerwijderService;
using Zwemclub.ViewModels.Gebruiker;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class GebruikerController(UserManager<CustomUser> userManager
        ,IUnitOfWork unitOfWork,
        IGebruikerVerwijderService gebruikerVerwijderService) : Controller
    {



        [HttpGet]
        public async Task<IActionResult> GebruikersBeheer(
            string? zoekNaam,
            string? rol)
        {
            var gebruikers = await unitOfWork.Gebruikers.GetAllAsync();

            // Enkel zoeken op voornaam en familienaam.
            if (!string.IsNullOrWhiteSpace(zoekNaam))
            {
                zoekNaam = zoekNaam.Trim();

                gebruikers = gebruikers
                    .Where(u =>
                        (u.Voornaam ?? "").Contains(
                            zoekNaam,
                            StringComparison.OrdinalIgnoreCase) ||
                        (u.Naam ?? "").Contains(
                            zoekNaam,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var model = new List<GebruikerBeheerOverzichtViewModel>();

            foreach (var gebruiker in gebruikers
                .OrderBy(u => u.Naam)
                .ThenBy(u => u.Voornaam))
            {
                var rollen = await userManager.GetRolesAsync(gebruiker);
                var gebruikersRol = rollen.FirstOrDefault() ?? "Geen rol";

                // Filteren op geselecteerde rol.
                if (!string.IsNullOrWhiteSpace(rol) &&
                    gebruikersRol != rol)
                {
                    continue;
                }

                model.Add(new GebruikerBeheerOverzichtViewModel
                {
                    Id = gebruiker.Id,
                    Voornaam = gebruiker.Voornaam ?? string.Empty,
                    Naam = gebruiker.Naam ?? string.Empty,
                    Email = gebruiker.Email ?? string.Empty,
                    UniekNummer = gebruiker.UniekNummer,
                    Rol = gebruikersRol,
                    IsActief = gebruiker.IsActief,
                    CanUsePictures = gebruiker.CanUsePictures
                });
            }

            // Geselecteerde filters bewaren in de view.
            ViewBag.ZoekNaam = zoekNaam ?? string.Empty;
            ViewBag.GeselecteerdeRol = rol ?? string.Empty;

            return View(model);
        }





        [HttpGet]
        public async Task<IActionResult> GebruikerDetail(string id)
        {
            var gebruiker = await userManager.FindByIdAsync(id);

            if (gebruiker == null)
                return NotFound();

            var rollen = await userManager.GetRolesAsync(gebruiker);

            var geslachten = await unitOfWork.Geslachten.GetAllAsync();


            var model = new GebruikerBeheerDetailViewModel
            {
                Id = gebruiker.Id,
                Voornaam = gebruiker.Voornaam,
                Naam = gebruiker.Naam,
                Geboortedatum = gebruiker.Geboortedatum,
                GeslachtId = gebruiker.GeslachtId,
                UniekNummer = gebruiker.UniekNummer,
                FederatieNummer = gebruiker.FederatieNummer,
                Telefoonnummer = gebruiker.PhoneNumber,
                Rol = rollen.FirstOrDefault() ?? string.Empty,
                HuidigeRol = rollen.FirstOrDefault() ?? string.Empty,
                IsActief = gebruiker.IsActief,
                CanUsePictures = gebruiker.CanUsePictures,
                Geslachten = geslachten
                .OrderBy(g => g.Naam)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Naam
                })
                .ToList(),
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GebruikerDetail(
    GebruikerBeheerDetailViewModel model)
        {
            var gebruiker = await userManager.FindByIdAsync(model.Id);

            if (gebruiker == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await VulGeslachtenAsync(model);
                return View(model);
            }

            var huidigeRollen = await userManager.GetRolesAsync(gebruiker);
            var huidigeRol = huidigeRollen.FirstOrDefault() ?? string.Empty;

            string[] toegestaneRollen =
            [
                "Zwemmer",
                "Ouder",
                "Trainer",
                "Kind",
                "Voorzitter"
            ];

            if (!toegestaneRollen.Contains(model.Rol))
            {
                ModelState.AddModelError(
                    nameof(model.Rol),
                    "Deze gebruikersrol is niet geldig.");

                await VulGeslachtenAsync(model);
                return View(model);
            }

            // Federatienummer normaliseren.
            var federatieNummer = string.IsNullOrWhiteSpace(model.FederatieNummer)
                ? null
                : model.FederatieNummer.Trim();

            // Controleren of het federatienummer al bestaat.
            if (federatieNummer != null)
            {
                bool bestaatAl = await userManager.Users.AnyAsync(u =>
                    u.Id != gebruiker.Id &&
                    u.FederatieNummer == federatieNummer);

                if (bestaatAl)
                {
                    ModelState.AddModelError(
                        nameof(model.FederatieNummer),
                        "Dit federatienummer is al aan een andere gebruiker gekoppeld.");

                    await VulGeslachtenAsync(model);
                    return View(model);
                }
            }

            // Gebruikersgegevens bijwerken.
            gebruiker.Voornaam = model.Voornaam;
            gebruiker.Naam = model.Naam;
            gebruiker.Geboortedatum = model.Geboortedatum;
            gebruiker.GeslachtId = model.GeslachtId;
            gebruiker.FederatieNummer = federatieNummer;
            gebruiker.PhoneNumber = model.Telefoonnummer;
            gebruiker.IsActief = model.IsActief;
            gebruiker.CanUsePictures = model.CanUsePictures;

            var resultaat = await userManager.UpdateAsync(gebruiker);

            if (!resultaat.Succeeded)
            {
                foreach (var error in resultaat.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await VulGeslachtenAsync(model);
                return View(model);
            }

            // Als de rol niet verandert, zijn we klaar.
            if (model.Rol == huidigeRol)
            {
                TempData["Success"] =
                    "De gebruikersgegevens zijn bijgewerkt.";

                return RedirectToAction(
                    nameof(GebruikerDetail),
                    new { id = gebruiker.Id });
            }

            // Alleen de gebruikers-ID en nieuwe rol gaan naar de bevestiging.
            var bevestigingModel = new BevestigRolWijzigingViewModel
            {
                GebruikerId = gebruiker.Id,
                Voornaam = gebruiker.Voornaam,
                Naam = gebruiker.Naam,
                Email = gebruiker.Email,
                HuidigeRol = huidigeRol,
                NieuweRol = model.Rol
            };

            return View("BevestigRolWijziging", bevestigingModel);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BevestigRolWijziging(
        BevestigRolWijzigingViewModel model)
        {
            var gebruiker = await userManager.FindByIdAsync(model.GebruikerId);

            if (gebruiker == null)
                return NotFound();

            string[] toegestaneRollen =
            [
                "Zwemmer",
                "Ouder",
                "Trainer",
                "Kind",
                "Voorzitter"
            ];

            if (string.IsNullOrWhiteSpace(model.NieuweRol) ||
                !toegestaneRollen.Contains(model.NieuweRol))
            {
                return BadRequest();
            }

            // De actuele rollen opnieuw uit de database ophalen.
            var huidigeRollen = await userManager.GetRolesAsync(gebruiker);

            if (huidigeRollen.Contains(model.NieuweRol))
            {
                TempData["Success"] = "De gebruiker heeft deze rol al.";

                return RedirectToAction(
                    nameof(GebruikerDetail),
                    new { id = gebruiker.Id });
            }

            // Oude rollen verwijderen.
            if (huidigeRollen.Any())
            {
                var verwijderResultaat = await userManager.RemoveFromRolesAsync(
                    gebruiker,
                    huidigeRollen);

                if (!verwijderResultaat.Succeeded)
                {
                    TempData["Error"] =
                        "De huidige gebruikersrol kon niet verwijderd worden.";

                    return RedirectToAction(
                        nameof(GebruikerDetail),
                        new { id = gebruiker.Id });
                }
            }

            // Nieuwe rol toevoegen.
            var toevoegResultaat = await userManager.AddToRoleAsync(
                gebruiker,
                model.NieuweRol);

            if (!toevoegResultaat.Succeeded)
            {
                // Probeer de oorspronkelijke rollen te herstellen.
                if (huidigeRollen.Any())
                {
                    await userManager.AddToRolesAsync(
                        gebruiker,
                        huidigeRollen);
                }

                TempData["Error"] =
                    "De nieuwe gebruikersrol kon niet worden toegevoegd.";

                return RedirectToAction(
                    nameof(GebruikerDetail),
                    new { id = gebruiker.Id });
            }

            TempData["Success"] =
                "De gebruikersrol werd succesvol gewijzigd.";

            return RedirectToAction(
                nameof(GebruikerDetail),
                new { id = gebruiker.Id });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnnuleerRolWijziging(
            string gebruikerId)
        {
            var gebruiker = await userManager.FindByIdAsync(gebruikerId);

            if (gebruiker == null)
                return NotFound();

            TempData["Success"] =
                "De rolwijziging werd geannuleerd. De gebruikersgegevens zijn wel opgeslagen.";

            return RedirectToAction(
                nameof(GebruikerDetail),
                new { id = gebruiker.Id });
        }

        private async Task VulGeslachtenAsync(
            GebruikerBeheerDetailViewModel model)
        {
            var geslachten = await unitOfWork.Geslachten.GetAllAsync();

            model.Geslachten = geslachten
                .OrderBy(g => g.Naam)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Naam
                })
                .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerwijderGebruiker(string id)
        {
            var huidigeGebruikerId = userManager.GetUserId(User);

            if (id == huidigeGebruikerId)
            {
                TempData["Error"] =
                    "Je kunt je eigen account niet verwijderen.";

                return RedirectToAction(nameof(GebruikersBeheer));
            }

            var gebruiker = await userManager.FindByIdAsync(id);

            if (gebruiker is null)
                return NotFound();

            var result = await gebruikerVerwijderService
                .VerwijderGebruikerAsync(gebruiker);

            if (!result.Succeeded)
            {
                TempData["Error"] =
                    "Er ging iets mis bij het verwijderen van de gebruiker.";

                return RedirectToAction(nameof(GebruikersBeheer));
            }

            TempData["Success"] =
                "De gebruiker werd succesvol verwijderd.";

            return RedirectToAction(nameof(GebruikersBeheer));
        }


        [HttpGet]
        public async Task<IActionResult> BevestigVerwijdering(string id)
        {
            var gebruiker = await userManager.FindByIdAsync(id);

            if (gebruiker == null)
                return NotFound();

            var model = new BevestigVerwijderingViewModel
            {
                GebruikerId = gebruiker.Id,
                Voornaam = gebruiker.Voornaam,
                Naam = gebruiker.Naam,
                Email = gebruiker.Email
            };

            return View(model);
        }

        
    }
}
