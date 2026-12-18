
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.WedstrijdService;
using Zwemclub.ViewModels;
using Zwemclub.ViewModels.KinderenViewModels;
using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Ouder,Voorzitter")]
    public class KinderenController(
        UserManager<CustomUser> userManager,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IWedstrijdService wedstrijdService) : Controller
    {
        // =========================================================
        // KINDEREN OVERZICHT
        // =========================================================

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
                .Where(vz =>
                    vz.VoogdId == ouder.Id &&
                    gebruikersPerId.ContainsKey(vz.ZwemmerId))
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
                .OrderBy(k => k.VolledigeNaam)
                .ToList();

            var ouderNaam = $"{ouder.Voornaam} {ouder.Naam}".Trim();

            var vm = new KinderenBeheerViewModel
            {
                OuderNaam = string.IsNullOrWhiteSpace(ouderNaam)
                    ? (ouder.Email ?? "Ouder")
                    : ouderNaam,

                Kinderen = kinderen
            };

            return View(vm);
        }

        // =========================================================
        // WEDSTRIJDEN VAN EEN KIND
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> WedstrijdenKind(string kindId)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            var (kind, foutmelding) =
                await HaalGekoppeldKindOpAsync(ouder.Id, kindId);

            if (kind is null)
            {
                TempData["Error"] = foutmelding;
                return RedirectToAction(nameof(Index));
            }

            var isKindRol = await userManager.IsInRoleAsync(kind, "Kind");

            var wedstrijden = await GetAlleDeelnamesVoorKindAsync(kind);

            var vandaag = DateOnly.FromDateTime(DateTime.Today);
            var volledigeNaam = $"{kind.Voornaam} {kind.Naam}".Trim();

            var vm = new MijnWedstrijdenViewModel
            {
                ZwemmerNaam = string.IsNullOrWhiteSpace(volledigeNaam)
                    ? (kind.UniekNummer ?? kind.Email ?? "Kind")
                    : volledigeNaam,

                ZwemmerEmail = kind.Email ?? string.Empty,

                MagBevestigenEnAnnuleren = isKindRol,

                AankomendeWedstrijden = wedstrijden
                    .Where(w => w.Datum >= vandaag)
                    .OrderBy(w => w.Datum)
                    .ThenBy(w => w.Startuur)
                    .ToList(),

                EerdereWedstrijden = wedstrijden
                    .Where(w => w.Datum < vandaag)
                    .OrderByDescending(w => w.Datum)
                    .ThenBy(w => w.Startuur)
                    .ToList()
            };

            ViewData["KindId"] = kind.Id;

            return View("~/Views/Wedstrijden/MijnWedstrijden.cshtml", vm);
        }

        // =========================================================
        // WEDSTRIJD BEVESTIGEN
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bevestigen(
            string kindId,
            int inschrijvingId)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            var (kind, foutmelding) =
                await HaalGekoppeldKindOpAsync(ouder.Id, kindId);

            if (kind is null)
            {
                TempData["Error"] = foutmelding;
                return RedirectToAction(nameof(Index));
            }

            if (!await userManager.IsInRoleAsync(kind, "Kind"))
            {
                TempData["Error"] =
                    "Dit account heeft de rol Zwemmer: je kunt de wedstrijden bekijken, maar niet zelf bevestigen of annuleren.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            var deelnames = await GetAlleDeelnamesVoorKindAsync(kind);

            var deelname = deelnames.FirstOrDefault(
                d => d.InschrijvingId == inschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Deze inschrijving kon niet worden gevonden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsGeannuleerd)
            {
                TempData["Error"] =
                    "Een geannuleerde inschrijving kan niet meer bevestigd worden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsDefinitiefBevestigd)
            {
                TempData["Error"] =
                    "Deze inschrijving is al definitief bevestigd.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            var inschrijving = await unitOfWork.InschrijvingWedstrijden
                .GetByIdAsync(inschrijvingId);

            if (inschrijving is null ||
                inschrijving.ZwemmerId != kind.Id ||
                inschrijving.IsVerwijderd ||
                inschrijving.DatumAnnulatie != null)
            {
                return NotFound();
            }

            inschrijving.DatumDefinitief = DateTime.Now;

            await unitOfWork.SaveChangesAsync();

            TempData["Success"] =
                $"De deelname van '{kind.Voornaam} {kind.Naam}' aan '{deelname.WedstrijdNaam}' ({deelname.Reeks}) is definitief bevestigd.";

            return RedirectToAction(
                nameof(WedstrijdenKind),
                new { kindId = kind.Id });
        }

        // =========================================================
        // WEDSTRIJD ANNULEREN - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Annuleren(
            string kindId,
            int inschrijvingId)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            var (kind, foutmelding) =
                await HaalGekoppeldKindOpAsync(ouder.Id, kindId);

            if (kind is null)
            {
                TempData["Error"] = foutmelding;
                return RedirectToAction(nameof(Index));
            }

            if (!await userManager.IsInRoleAsync(kind, "Kind"))
            {
                TempData["Error"] =
                    "Dit account heeft de rol Zwemmer: je kunt de wedstrijden bekijken, maar niet zelf bevestigen of annuleren.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            var deelnames = await GetAlleDeelnamesVoorKindAsync(kind);

            var deelname = deelnames.FirstOrDefault(
                d => d.InschrijvingId == inschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Deze inschrijving kon niet worden gevonden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsDefinitiefBevestigd)
            {
                TempData["Error"] =
                    "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsGeannuleerd)
            {
                TempData["Error"] = "Deze inschrijving is al geannuleerd.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            ViewData["KindId"] = kind.Id;

            return View(
                "~/Views/Wedstrijden/Annuleren.cshtml",
                new AnnuleerInschrijvingViewModel
                {
                    InschrijvingId = inschrijvingId,
                    WedstrijdNaam = deelname.WedstrijdNaam,
                    Datum = deelname.Datum,
                    Reeks = deelname.Reeks,
                    Locatie = deelname.Locatie
                });
        }

        // =========================================================
        // WEDSTRIJD ANNULEREN - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuleren(
            string kindId,
            AnnuleerInschrijvingViewModel model)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            var (kind, foutmelding) =
                await HaalGekoppeldKindOpAsync(ouder.Id, kindId);

            if (kind is null)
            {
                TempData["Error"] = foutmelding;
                return RedirectToAction(nameof(Index));
            }

            if (!await userManager.IsInRoleAsync(kind, "Kind"))
            {
                TempData["Error"] =
                    "Dit account heeft de rol Zwemmer: je kunt de wedstrijden bekijken, maar niet zelf bevestigen of annuleren.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            var deelnames = await GetAlleDeelnamesVoorKindAsync(kind);

            var deelname = deelnames.FirstOrDefault(
                d => d.InschrijvingId == model.InschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Inschrijving niet gevonden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsDefinitiefBevestigd)
            {
                TempData["Error"] =
                    "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (deelname.IsGeannuleerd)
            {
                TempData["Error"] = "Deze inschrijving is al geannuleerd.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (!ModelState.IsValid)
            {
                model.WedstrijdNaam = deelname.WedstrijdNaam;
                model.Datum = deelname.Datum;
                model.Reeks = deelname.Reeks;
                model.Locatie = deelname.Locatie;

                ViewData["KindId"] = kind.Id;

                return View("~/Views/Wedstrijden/Annuleren.cshtml", model);
            }

            var inschrijving = await unitOfWork.InschrijvingWedstrijden
                .GetByIdAsync(model.InschrijvingId);

            if (inschrijving is null ||
                inschrijving.ZwemmerId != kind.Id ||
                inschrijving.IsVerwijderd)
            {
                return NotFound();
            }

            if (inschrijving.DatumDefinitief != null)
            {
                TempData["Error"] =
                    "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            if (inschrijving.DatumAnnulatie != null)
            {
                TempData["Error"] = "Deze inschrijving is al geannuleerd.";

                return RedirectToAction(
                    nameof(WedstrijdenKind),
                    new { kindId = kind.Id });
            }

            inschrijving.DatumAnnulatie = DateTime.Now;
            inschrijving.RedenAnnulatie = model.AnnulatieReden.Trim();

            await unitOfWork.SaveChangesAsync();

            TempData["Success"] =
                $"De inschrijving van '{kind.Voornaam} {kind.Naam}' voor '{deelname.WedstrijdNaam}' ({deelname.Reeks}) is geannuleerd.";

            return RedirectToAction(
                nameof(WedstrijdenKind),
                new { kindId = kind.Id });
        }

        // =========================================================
        // WEDSTRIJDEN OPHALEN VIA WEDSTRIJDSERVICE
        // =========================================================

        private async Task<List<WedstrijdDeelnameItemViewModel>>
            GetAlleDeelnamesVoorKindAsync(CustomUser kind)
        {
            return await wedstrijdService
                .GetWedstrijdenVoorZwemmerAsync(kind.Id);
        }

        // =========================================================
        // KIND KOPPELING CONTROLEREN
        // =========================================================

        private async Task<(CustomUser? Kind, string Foutmelding)>
            HaalGekoppeldKindOpAsync(string ouderId, string? kindId)
        {
            if (string.IsNullOrWhiteSpace(kindId))
                return (null, "Geen kind geselecteerd.");

            var koppelingen = await unitOfWork.VoogdZwemmers.GetAllAsync();

            var heeftKoppeling = koppelingen.Any(vz =>
                vz.VoogdId == ouderId &&
                vz.ZwemmerId == kindId);

            if (!heeftKoppeling)
            {
                return (
                    null,
                    "Er is geen actieve koppeling gevonden tussen jouw account en dit kind.");
            }

            var kind = await userManager.FindByIdAsync(kindId);

            if (kind is null || kind.IsVerwijderd == true)
            {
                return (
                    null,
                    "Het account van het kind kon niet worden gevonden.");
            }

            return (kind, string.Empty);
        }

        // =========================================================
        // NIEUW KIND AANMAKEN
        // =========================================================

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
                ModelState.AddModelError(
                    nameof(model.Geboortedatum),
                    "Geboortedatum is verplicht.");
            }
            else if (model.Geboortedatum.Value >
                     DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(
                    nameof(model.Geboortedatum),
                    "Geboortedatum kan niet in de toekomst liggen.");
            }

            if (!ModelState.IsValid)
                return View(model);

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
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            var toeTeWijzenRol =
                IsZestienOfOuder(kind.Geboortedatum)
                    ? "Zwemmer"
                    : "Kind";

            var roleResult = await userManager.AddToRoleAsync(
                kind,
                toeTeWijzenRol);

            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"Kon de rol {toeTeWijzenRol} niet toewijzen aan het kind.");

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

            TempData["Success"] =
                $"Kind '{kind.Voornaam} {kind.Naam}' is aangemaakt (Uniek nummer: {uniekNummer}) en gekoppeld aan je account.";

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // KIND ONTKOPPELEN - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Ontkoppelen(string? kindId)
        {
            if (string.IsNullOrWhiteSpace(kindId))
            {
                TempData["Error"] =
                    "Kies eerst een gekoppelde zwemmer om te ontkoppelen.";

                return RedirectToAction(nameof(Index));
            }

            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            var koppelingen = await unitOfWork.VoogdZwemmers.GetAllAsync();

            var koppeling = koppelingen.FirstOrDefault(vz =>
                vz.VoogdId == ouder.Id &&
                vz.ZwemmerId == kindId);

            if (koppeling is null)
            {
                TempData["Error"] =
                    "Er is geen actieve koppeling gevonden tussen jouw account en deze zwemmer.";

                return RedirectToAction(nameof(Index));
            }

            var zwemmer = await userManager.FindByIdAsync(kindId);

            if (zwemmer is null || zwemmer.IsVerwijderd == true)
            {
                TempData["Error"] =
                    "Het account van de zwemmer kon niet worden gevonden.";

                return RedirectToAction(nameof(Index));
            }

            if (!HeeftGeldigeContactgegevens(zwemmer, out var contactFout))
            {
                TempData["Error"] = contactFout;
                return RedirectToAction(nameof(Index));
            }

            var vm = new OntkoppelKindViewModel
            {
                KindId = zwemmer.Id,
                VolledigeNaam = $"{zwemmer.Voornaam} {zwemmer.Naam}".Trim(),
                UniekNummer = zwemmer.UniekNummer ?? string.Empty,
                Email = IsInternDummyEmail(zwemmer.Email)
                    ? null
                    : zwemmer.Email,
                Telefoonnummer = zwemmer.PhoneNumber
            };

            return View(vm);
        }

        // =========================================================
        // KIND ONTKOPPELEN - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ontkoppelen(
            OntkoppelKindViewModel model)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            if (string.IsNullOrWhiteSpace(model.KindId))
            {
                TempData["Error"] =
                    "Kies een gekoppeld kind om te ontkoppelen.";

                return RedirectToAction(nameof(Index));
            }

            if (!model.BevestigOntkoppelen)
            {
                TempData["Error"] =
                    "Vink de bevestiging aan om de koppeling te verbreken.";

                return RedirectToAction(nameof(Index));
            }

            var emailIngevuld = !string.IsNullOrWhiteSpace(model.Email);
            var telefoonIngevuld = !string.IsNullOrWhiteSpace(model.Telefoonnummer);

            if (!emailIngevuld && !telefoonIngevuld)
            {
                TempData["Error"] =
                    "Vul minstens een e-mailadres of een telefoonnummer in voor de zwemmer.";

                return RedirectToAction(nameof(Index));
            }

            var emailTrimmed = model.Email?.Trim();
            var telefoonTrimmed = model.Telefoonnummer?.Trim();

            if (emailIngevuld)
            {
                var emailValidator = new EmailAddressAttribute();

                if (!emailValidator.IsValid(emailTrimmed) ||
                    IsInternDummyEmail(emailTrimmed))
                {
                    TempData["Error"] =
                        "Geef een geldig e-mailadres op voor de zwemmer.";

                    return RedirectToAction(nameof(Index));
                }

                var bestaandeMetEmail =
                    await userManager.FindByEmailAsync(emailTrimmed!);

                if (bestaandeMetEmail is not null &&
                    bestaandeMetEmail.Id != model.KindId)
                {
                    TempData["Error"] =
                        "Dit e-mailadres is al in gebruik door een ander account.";

                    return RedirectToAction(nameof(Index));
                }
            }

            if (telefoonIngevuld)
            {
                var phoneValidator = new PhoneAttribute();

                if (!phoneValidator.IsValid(telefoonTrimmed))
                {
                    TempData["Error"] =
                        "Geef een geldig telefoonnummer op voor de zwemmer.";

                    return RedirectToAction(nameof(Index));
                }
            }

            var koppelingen = await unitOfWork.VoogdZwemmers.GetAllAsync();

            var koppeling = koppelingen.FirstOrDefault(vz =>
                vz.VoogdId == ouder.Id &&
                vz.ZwemmerId == model.KindId);

            if (koppeling is null)
            {
                TempData["Error"] =
                    "Er is geen actieve koppeling gevonden tussen jouw account en deze zwemmer.";

                return RedirectToAction(nameof(Index));
            }

            var zwemmer = await userManager.FindByIdAsync(model.KindId);

            if (zwemmer is null || zwemmer.IsVerwijderd == true)
            {
                TempData["Error"] =
                    "Het account van de zwemmer kon niet worden gevonden.";

                return RedirectToAction(nameof(Index));
            }

            if (emailIngevuld)
            {
                zwemmer.Email = emailTrimmed;
                zwemmer.NormalizedEmail = emailTrimmed!.ToUpperInvariant();
            }

            if (telefoonIngevuld)
            {
                zwemmer.PhoneNumber = telefoonTrimmed;
            }

            var updateResult = await userManager.UpdateAsync(zwemmer);

            if (!updateResult.Succeeded)
            {
                TempData["Error"] = string.Join(
                    " ",
                    updateResult.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }

            unitOfWork.VoogdZwemmers.Delete(koppeling);

            await unitOfWork.SaveChangesAsync();

            await ZetOmNaarZwemmerIndienZestienPlusAsync(zwemmer);

            if (emailIngevuld && !string.IsNullOrWhiteSpace(emailTrimmed))
            {
                var token =
                    await userManager.GeneratePasswordResetTokenAsync(zwemmer);

                var setPasswordUrl = Url.Action(
                    action: "WachtwoordInstellen",
                    controller: "Account",
                    values: new { userId = zwemmer.Id, token },
                    protocol: Request.Scheme)
                    ?? "/Account/WachtwoordInstellen";

                var vervangingen = new Dictionary<string, string>
                {
                    ["Voornaam"] = zwemmer.Voornaam ?? string.Empty,
                    ["Naam"] = zwemmer.Naam ?? string.Empty,
                    ["UniekNummer"] = zwemmer.UniekNummer ?? string.Empty,
                    ["Email"] = emailTrimmed,
                    ["WachtwoordLink"] = setPasswordUrl
                };
                try 
                {
                    await emailService.SendTemplateEmailAsync(
                    sjabloonNaam: "WachtwoordInstellenZwemmer",
                    ontvanger: emailTrimmed,
                    vervangingen: vervangingen);
                }
                catch (InvalidOperationException ex)
                {
                    TempData["Fout"] = ex.Message;
                }
                catch (Exception)
                {
                    TempData["Fout"] = "Er is een onverwachte fout opgetreden bij het verzenden van de e-mail.";
                }
            }

            TempData["Success"] =
                $"'{zwemmer.Voornaam} {zwemmer.Naam}' ({zwemmer.UniekNummer}) is ontkoppeld. Het unieke nummer blijft behouden" +
                (emailIngevuld
                    ? " en er is een e-mail verstuurd om een wachtwoord in te stellen."
                    : ".");

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // BESTAAND KIND ONTKOPPELEN / ACCOUNT HELPERS
        // =========================================================

        private static bool IsZestienOfOuder(DateOnly? geboortedatum)
        {
            if (!geboortedatum.HasValue)
                return false;

            var vandaag = DateOnly.FromDateTime(DateTime.Today);
            var geboorte = geboortedatum.Value;

            var leeftijd = vandaag.Year - geboorte.Year;

            if (geboorte > vandaag.AddYears(-leeftijd))
                leeftijd--;

            return leeftijd >= 16;
        }

        private async Task ZetOmNaarZwemmerIndienZestienPlusAsync(
            CustomUser gebruiker)
        {
            if (!IsZestienOfOuder(gebruiker.Geboortedatum))
                return;

            if (await userManager.IsInRoleAsync(gebruiker, "Kind"))
            {
                await userManager.RemoveFromRoleAsync(gebruiker, "Kind");
            }

            if (!await userManager.IsInRoleAsync(gebruiker, "Zwemmer"))
            {
                await userManager.AddToRoleAsync(gebruiker, "Zwemmer");
            }
        }

        private static bool IsInternDummyEmail(string? email) =>
            !string.IsNullOrWhiteSpace(email) &&
            email.EndsWith(
                "@kind.zwemclub.local",
                StringComparison.OrdinalIgnoreCase);

        private static bool HeeftGeldigeContactgegevens(
            CustomUser zwemmer,
            out string foutmelding)
        {
            foutmelding = string.Empty;

            var heeftEchtEmail =
                !string.IsNullOrWhiteSpace(zwemmer.Email) &&
                !IsInternDummyEmail(zwemmer.Email);

            var heeftTelefoon =
                !string.IsNullOrWhiteSpace(zwemmer.PhoneNumber);

            if (!heeftEchtEmail && !heeftTelefoon)
            {
                foutmelding =
                    "Ontkoppelen is niet mogelijk: het zwemmer-account heeft nog geen geldig e-mailadres of telefoonnummer.";

                return false;
            }

            if (heeftEchtEmail)
            {
                var emailValidator = new EmailAddressAttribute();

                if (!emailValidator.IsValid(zwemmer.Email))
                {
                    foutmelding =
                        "Foutief e-mailadres op het zwemmer-account. Controleer de gegevens voordat je ontkoppelt.";

                    return false;
                }
            }

            if (heeftTelefoon)
            {
                var phoneValidator = new PhoneAttribute();

                if (!phoneValidator.IsValid(zwemmer.PhoneNumber))
                {
                    foutmelding =
                        "Foutief telefoonnummer op het zwemmer-account. Controleer de gegevens voordat je ontkoppelt.";

                    return false;
                }
            }

            return true;
        }

        private async Task<string> GenereerUniekNummerAsync()
        {
            var bestaandeGebruikers =
                await unitOfWork.Gebruikers.GetAllAsync();

            var hoogsteVolgnummer = 0;

            foreach (var gebruiker in bestaandeGebruikers)
            {
                if (!string.IsNullOrWhiteSpace(gebruiker.UniekNummer) &&
                    gebruiker.UniekNummer.StartsWith("ZC-"))
                {
                    var deel =
                        gebruiker.UniekNummer["ZC-".Length..];

                    if (int.TryParse(deel, out var getal) &&
                        getal > hoogsteVolgnummer)
                    {
                        hoogsteVolgnummer = getal;
                    }
                }
            }

            return $"ZC-{(hoogsteVolgnummer + 1):D4}";
        }

        // =========================================================
        // BESTAAND KIND KOPPELEN - GET
        // =========================================================

        [HttpGet]
        public IActionResult BestaandKindKoppelen()
        {
            return View(new BestaandKindKoppelenViewModel());
        }

        // =========================================================
        // BESTAAND KIND KOPPELEN - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BestaandKindKoppelen(
            BestaandKindKoppelenViewModel model)
        {
            var ouder = await userManager.GetUserAsync(User);

            if (ouder is null)
                return Challenge();

            if (model.Geboortedatum.HasValue &&
                model.Geboortedatum.Value >
                DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(
                    nameof(model.Geboortedatum),
                    "Geboortedatum kan niet in de toekomst liggen.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var ingevoerdNummer = model.UniekNummer.Trim();

            var alleGebruikers =
                await unitOfWork.Gebruikers.GetAllAsync();

            var kind = alleGebruikers.FirstOrDefault(g =>
                g.IsVerwijderd != true &&
                !string.IsNullOrWhiteSpace(g.UniekNummer) &&
                string.Equals(
                    g.UniekNummer.Trim(),
                    ingevoerdNummer,
                    StringComparison.OrdinalIgnoreCase) &&
                g.Geboortedatum == model.Geboortedatum);

            if (kind is null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Geen actief kindaccount gevonden met deze combinatie van uniek nummer en geboortedatum.");

                return View(model);
            }

            if (kind.Id == ouder.Id)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Je kunt je eigen account niet als kind koppelen.");

                return View(model);
            }

            var isKindOfZwemmer =
                await userManager.IsInRoleAsync(kind, "Kind") ||
                await userManager.IsInRoleAsync(kind, "Zwemmer");

            if (!isKindOfZwemmer)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Dit account is geen kind- of zwemmeraccount.");

                return View(model);
            }

            var alleKoppelingen =
                await unitOfWork.VoogdZwemmers.GetAllAsync();

            var bestaatAl = alleKoppelingen.Any(vz =>
                vz.VoogdId == ouder.Id &&
                vz.ZwemmerId == kind.Id);

            if (bestaatAl)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Dit kind is al gekoppeld aan jouw account.");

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

            TempData["Success"] =
                $"'{kind.Voornaam} {kind.Naam}' ({kind.UniekNummer}) is gekoppeld aan je account.";

            return RedirectToAction(nameof(Index));
        }
    }
}
