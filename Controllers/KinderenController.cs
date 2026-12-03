using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.ViewModels;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Ouder")]
    public class KinderenController(
        UserManager<CustomUser> userManager,
        IUnitOfWork unitOfWork) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ouder = await userManager.GetUserAsync(User);
            if (ouder is null)
                return Challenge();

            var alleKoppelingen = await unitOfWork.VoogdZwemmers.GetAllAsync();
            var alleGebruikers = await unitOfWork.Gebruikers.GetAllAsync();

            var gebruikersPerId = alleGebruikers.ToDictionary(g => g.Id);

            var kinderen = alleKoppelingen
                .Where(vz => vz.VoogdId == ouder.Id && gebruikersPerId.ContainsKey(vz.ZwemmerId))
                .Select(vz =>
                {
                    var kind = gebruikersPerId[vz.ZwemmerId];
                    return new GekoppeldKindItemViewModel
                    {
                        KindId = kind.Id,
                        VolledigeNaam = $"{kind.Voornaam} {kind.Naam}".Trim(),
                        UniekNummer = kind.UniekNummer ?? string.Empty,
                        Geboortedatum = kind.Geboortedatum
                    };
                })
                .ToList()
                .OrderBy(k => k.VolledigeNaam)
                .ToList();

            var ouderNaam = $"{ouder.Voornaam} {ouder.Naam}".Trim();
            var vm = new KinderenBeheerViewModel
            {
                OuderNaam = string.IsNullOrWhiteSpace(ouderNaam) ? (ouder.Email ?? "Ouder") : ouderNaam,
                Kinderen = kinderen
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Toevoegen()
        {
            return View(new NieuwKindViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toevoegen(NieuwKindViewModel model)
        {
            var ouder = await userManager.GetUserAsync(User);
            if (ouder is null)
                return Challenge();

            if (!model.Geboortedatum.HasValue)
            {
                ModelState.AddModelError(nameof(model.Geboortedatum), "Geboortedatum is verplicht.");
            }
            else if (model.Geboortedatum.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(nameof(model.Geboortedatum), "Geboortedatum kan niet in de toekomst liggen.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var uniekNummer = await GenereerUniekNummerAsync();
            var internEmail = $"{uniekNummer.ToLowerInvariant()}@kind.zwemclub.local";

            var kind = new CustomUser
            {
                UserName = uniekNummer,
                NormalizedUserName = uniekNummer.ToUpperInvariant(),
                Email = internEmail,
                NormalizedEmail = internEmail.ToUpperInvariant(),
                EmailConfirmed = false,
                Voornaam = model.Voornaam.Trim(),
                Naam = model.Naam.Trim(),
                Geboortedatum = model.Geboortedatum,
                GeslachtId = model.GeslachtId,
                UniekNummer = uniekNummer,
                IsActief = true,
                IsVerwijderd = false,
                PhoneNumber = null
            };

            var createResult = await userManager.CreateAsync(kind);
            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            var roleResult = await userManager.AddToRoleAsync(kind, "Zwemmer");
            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Kon de rol Zwemmer niet toewijzen aan het kind.");
                return View(model);
            }

            var koppeling = new VoogdZwemmer
            {
                VoogdId = ouder.Id,
                ZwemmerId = kind.Id,
                IsMailGestuurd = false
            };

            await unitOfWork.VoogdZwemmers.AddAsync(koppeling);
            await unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"Kind '{kind.Voornaam} {kind.Naam}' is aangemaakt (Uniek nummer: {uniekNummer}) en gekoppeld aan je account.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult BestaandKindKoppelen()
        {
            return View();
        }

        [HttpGet]
        public IActionResult WedstrijdenKind(string? kindId)
        {
            ViewData["KindId"] = kindId;
            return View();
        }

        private async Task<string> GenereerUniekNummerAsync()
        {
            var bestaandeGebruikers = await unitOfWork.Gebruikers.GetAllAsync();

            var hoogsteVolgnummer = 0;
            foreach (var gebruiker in bestaandeGebruikers)
            {
                if (!string.IsNullOrWhiteSpace(gebruiker.UniekNummer) &&
                    gebruiker.UniekNummer.StartsWith("ZC-"))
                {
                    var deel = gebruiker.UniekNummer["ZC-".Length..];
                    if (int.TryParse(deel, out var getal) && getal > hoogsteVolgnummer)
                    {
                        hoogsteVolgnummer = getal;
                    }
                }
            }

            return $"ZC-{(hoogsteVolgnummer + 1):D4}";
        }
    }
}