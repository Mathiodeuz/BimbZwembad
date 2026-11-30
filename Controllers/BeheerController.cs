using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;
using Zwemclub.Services.GebruikerVerwijderService;
using Zwemclub.ViewModels.BeheerViewModels;

namespace Zwemclub.Controllers
{
    public class BeheerController(UserManager<CustomUser> userManager
        ,IUnitOfWork unitOfWork,
        IGebruikerVerwijderService gebruikerVerwijderService) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GebruikersBeheer()
        {
            var gebruikers = await unitOfWork.Gebruikers.GetAllAsync();

            var gesorteertGebruikers = gebruikers
            .OrderBy(u => u.Naam)
            .ThenBy(u=>u.Voornaam)
            .ToList();

            var model = new List<GebruikerBeheerOverzichtViewModel>();

            foreach (var gebruiker in gesorteertGebruikers)
            {
                var rollen = await userManager.GetRolesAsync(gebruiker);

                model.Add(new GebruikerBeheerOverzichtViewModel
                {
                    Id = gebruiker.Id,
                    Voornaam = gebruiker.Voornaam,
                    Naam = gebruiker.Naam,
                    Email = gebruiker.Email ?? string.Empty,
                    UniekNummer = gebruiker.UniekNummer,
                    Rol = rollen.FirstOrDefault() ?? "Geen rol",
                    IsActief = gebruiker.IsActief
                });
            }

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

            
            if (model.Rol != huidigeRol)
            {
                var bevestigingModel = new BevestigRolWijzigingViewModel
                {
                    GebruikerId = gebruiker.Id,
                    Voornaam = model.Voornaam,
                    Naam = model.Naam,
                    Email = gebruiker.Email,
                    Geboortedatum = model.Geboortedatum,
                    GeslachtId = model.GeslachtId,
                    FederatieNummer = model.FederatieNummer,
                    Telefoonnummer = model.Telefoonnummer,
                    IsActief = model.IsActief,
                    HuidigeRol = huidigeRol,
                    NieuweRol = model.Rol
                };

                return View("BevestigRolWijziging", bevestigingModel);
            }

            
            gebruiker.Voornaam = model.Voornaam;
            gebruiker.Naam = model.Naam;
            gebruiker.Geboortedatum = model.Geboortedatum;
            gebruiker.GeslachtId = model.GeslachtId;
            gebruiker.FederatieNummer = model.FederatieNummer;
            gebruiker.PhoneNumber = model.Telefoonnummer;
            gebruiker.IsActief = model.IsActief;

            var resultaat = await userManager.UpdateAsync(gebruiker);

            if (!resultaat.Succeeded)
            {
                foreach (var error in resultaat.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await VulGeslachtenAsync(model);
                return View(model);
            }

            TempData["Success"] = "De gebruikersgegevens zijn bijgewerkt.";

            return RedirectToAction(nameof(GebruikerDetail), new { id = gebruiker.Id });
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
        "Voorzitter"
            ];

            if (!toegestaneRollen.Contains(model.NieuweRol))
                return BadRequest();

            var huidigeRollen = await userManager.GetRolesAsync(gebruiker);
            var huidigeRol = huidigeRollen.FirstOrDefault() ?? string.Empty;

            
            if (huidigeRol == model.NieuweRol)
            {
                TempData["Success"] = "De gebruiker heeft deze rol al.";

                return RedirectToAction(
                    nameof(GebruikerDetail),
                    new { id = gebruiker.Id });
            }

            
            var verwijderResultaat = await userManager.RemoveFromRolesAsync(
                gebruiker, huidigeRollen);

            if (!verwijderResultaat.Succeeded)
                return BadRequest("De huidige rol kon niet verwijderd worden.");

            
            var toevoegResultaat = await userManager.AddToRoleAsync(
                gebruiker, model.NieuweRol);

            if (!toevoegResultaat.Succeeded)
            {
                
                if (huidigeRollen.Any())
                    await userManager.AddToRolesAsync(gebruiker, huidigeRollen);

                return BadRequest("De nieuwe rol kon niet worden toegevoegd.");
            }

            
            gebruiker.Voornaam = model.Voornaam;
            gebruiker.Naam = model.Naam;
            gebruiker.Geboortedatum = model.Geboortedatum;
            gebruiker.GeslachtId = model.GeslachtId;
            gebruiker.FederatieNummer = model.FederatieNummer;
            gebruiker.PhoneNumber = model.Telefoonnummer;
            gebruiker.IsActief = model.IsActief;

            var updateResultaat = await userManager.UpdateAsync(gebruiker);

            if (!updateResultaat.Succeeded)
            {
                
                await userManager.RemoveFromRoleAsync(gebruiker, model.NieuweRol);

                if (huidigeRollen.Any())
                    await userManager.AddToRolesAsync(gebruiker, huidigeRollen);

                return BadRequest("De gebruikersgegevens konden niet worden bijgewerkt.");
            }

            TempData["Success"] = "De gebruikersgegevens en rol zijn bijgewerkt.";

            return RedirectToAction(
                nameof(GebruikerDetail),
                new { id = gebruiker.Id });
        }


        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnnuleerRolWijziging(
        BevestigRolWijzigingViewModel model)
        {
            var gebruiker = await userManager.FindByIdAsync(model.GebruikerId);

            if (gebruiker == null)
                return NotFound();

            var huidigeRollen = await userManager.GetRolesAsync(gebruiker);
            var huidigeRol = huidigeRollen.FirstOrDefault() ?? string.Empty;

            var editModel = new GebruikerBeheerDetailViewModel
            {
                Id = gebruiker.Id,
                Voornaam = model.Voornaam,
                Naam = model.Naam,
                Geboortedatum = model.Geboortedatum,
                GeslachtId = model.GeslachtId,
                FederatieNummer = model.FederatieNummer,
                Telefoonnummer = model.Telefoonnummer,
                IsActief = model.IsActief,
                Rol = huidigeRol,
                HuidigeRol = huidigeRol
            };

            await VulGeslachtenAsync(editModel);

            return View("GebruikerDetail", editModel);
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

        public async Task<IActionResult> MailsBeheer()
        {
            return View();
        }

        public async Task<IActionResult> ParametersBeheer()
        {
            return View();
        }

        public async Task<IActionResult> WedstrijdenBeheer()
        {
            return View();
        }

        public async Task<IActionResult> WedstrijdReeksenBeheer()
        {
            return View();
        }
    }
}
