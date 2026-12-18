using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.WedstrijdService;
using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Zwemmer,Kind,Voorzitter")]
    public class WedstrijdenController(
        UserManager<CustomUser> userManager,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IWedstrijdService wedstrijdService) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var basisWedstrijden = await unitOfWork.Wedstrijden.GetAllAsync();

            var wedstrijden = new List<Wedstrijd>();

            foreach (var wedstrijd in basisWedstrijden.Where(w => !w.IsVerwijderd))
            {
                var volledigeWedstrijd =
                    await unitOfWork.Wedstrijden.GetPubliekAsync(wedstrijd.Id);

                if (volledigeWedstrijd != null)
                    wedstrijden.Add(volledigeWedstrijd);
            }

            return View(wedstrijden.OrderByDescending(w => w.Datum));
        }

        [HttpGet]
        public async Task<IActionResult> MijnWedstrijden()
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var wedstrijden = await wedstrijdService.GetWedstrijdenVoorZwemmerAsync(user.Id);

            var vandaag = DateOnly.FromDateTime(DateTime.Today);

            var volledigeNaam = $"{user.Voornaam} {user.Naam}".Trim();

            var vm = new MijnWedstrijdenViewModel
            {
                ZwemmerNaam = string.IsNullOrWhiteSpace(volledigeNaam)
                    ? user.Email ?? "Zwemmer"
                    : volledigeNaam,

                ZwemmerEmail = user.Email ?? string.Empty,

                AankomendeWedstrijden = wedstrijden
                    .Where(w => w.Datum >= vandaag)
                    .OrderBy(w => w.Datum)
                    .ThenBy(w => w.Startuur)
                    .ToList(),

                EerdereWedstrijden = wedstrijden
                    .Where(w => w.Datum < vandaag)
                    .OrderByDescending(w => w.Datum)
                    .ToList()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var alleDeelnames = await wedstrijdService.GetWedstrijdenVoorZwemmerAsync(user.Id);
            var wedstrijdItems = alleDeelnames.Where(d => d.WedstrijdId == id).ToList();
            if (wedstrijdItems.Count == 0)
                return NotFound();

            var eerste = wedstrijdItems.First();

            var vm = new WedstrijdDetailViewModel
            {
                WedstrijdId = eerste.WedstrijdId,
                WedstrijdNaam = eerste.WedstrijdNaam,
                Datum = eerste.Datum,
                DeadlineInschrijven = eerste.DeadlineInschrijven,
                UrlWedstrijd = eerste.UrlWedstrijd,
                PlaatsNaam = eerste.Locatie,
                Reeksen = wedstrijdItems
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bevestigen(int inschrijvingId)
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var inschrijving = await unitOfWork.InschrijvingWedstrijden
                .GetByIdAsync(inschrijvingId);

            if (inschrijving is null ||
                inschrijving.ZwemmerId != user.Id ||
                inschrijving.IsVerwijderd)
            {
                return NotFound();
            }

            if (inschrijving.DatumAnnulatie != null)
            {
                TempData["Error"] = "Een geannuleerde inschrijving kan niet meer bevestigd worden.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (inschrijving.DatumDefinitief != null)
            {
                TempData["Error"] = "Deze inschrijving is al definitief bevestigd.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            inschrijving.DatumDefinitief = DateTime.Now;

            await unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Je deelname werd definitief bevestigd.";

            return RedirectToAction(nameof(MijnWedstrijden));
        }

        [HttpGet]
        public async Task<IActionResult> Annuleren(int inschrijvingId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var alleDeelnames = await wedstrijdService.GetWedstrijdenVoorZwemmerAsync(user.Id);
            var deelname = alleDeelnames.FirstOrDefault(d => d.InschrijvingId == inschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Deze inschrijving kon niet worden gevonden.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (deelname.IsDefinitiefBevestigd)
            {
                TempData["Error"] = "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (deelname.IsGeannuleerd)
            {
                TempData["Error"] = "Deze inschrijving is al geannuleerd.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            return View(new AnnuleerInschrijvingViewModel
            {
                InschrijvingId = inschrijvingId,
                WedstrijdNaam = deelname.WedstrijdNaam,
                Datum = deelname.Datum,
                Reeks = deelname.Reeks,
                Locatie = deelname.Locatie
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuleren(
    AnnuleerInschrijvingViewModel model)
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var inschrijving = await unitOfWork.InschrijvingWedstrijden
                .GetByIdAsync(model.InschrijvingId);

            if (inschrijving is null ||
                inschrijving.ZwemmerId != user.Id ||
                inschrijving.IsVerwijderd)
            {
                return NotFound();
            }

            if (inschrijving.DatumDefinitief != null)
            {
                TempData["Error"] =
                    "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";

                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (inschrijving.DatumAnnulatie != null)
            {
                TempData["Error"] = "Deze inschrijving is al geannuleerd.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (!ModelState.IsValid)
            {
                // Reload the registration information for the view.
                var wedstrijden = await wedstrijdService.GetWedstrijdenVoorZwemmerAsync(user.Id);

                var deelname = wedstrijden.FirstOrDefault(
                    w => w.InschrijvingId == model.InschrijvingId);

                if (deelname is null)
                    return NotFound();

                model.WedstrijdNaam = deelname.WedstrijdNaam;
                model.Datum = deelname.Datum;
                model.Reeks = deelname.Reeks;
                model.Locatie = deelname.Locatie;

                return View(model);
            }

            var annulatiedatum = DateTime.Now;
            var reden = model.AnnulatieReden.Trim();

            inschrijving.DatumAnnulatie = annulatiedatum;
            inschrijving.RedenAnnulatie = reden;

            await unitOfWork.SaveChangesAsync();

            var zwemmerNaam = $"{user.Voornaam} {user.Naam}".Trim();

            var vervangingen = new Dictionary<string, string>
{
    { "ZwemmerNaam", string.IsNullOrWhiteSpace(zwemmerNaam)
        ? user.Email ?? "Onbekend"
        : zwemmerNaam },
    { "WedstrijdNaam", model.WedstrijdNaam },
    { "WedstrijdDatum", model.Datum.ToString("dd-MM-yyyy") },
    { "Reeks", model.Reeks },
    { "Locatie", model.Locatie },
    { "AnnuleringDatum", annulatiedatum.ToString("dd-MM-yyyy HH:mm") },
    { "Reden", reden }
};

            // Mail naar de trainer
            if (!string.IsNullOrWhiteSpace(inschrijving.TrainerId))
            {
                var trainer = await userManager.FindByIdAsync(inschrijving.TrainerId);

                if (trainer != null && !string.IsNullOrWhiteSpace(trainer.Email))
                {
                    try
                    {
                        await emailService.SendTemplateEmailAsync(
                        "AnnuleringWedstrijdTrainer",
                        trainer.Email,
                        vervangingen);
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
            }

            // Mail naar de voogden
            var voogden = await unitOfWork.VoogdZwemmers
                .GetVoogdenAsync(user.Id);

            foreach (var koppeling in voogden)
            {
                var voogd = koppeling.Voogd;

                if (voogd.IsVerwijderd == true ||
                    string.IsNullOrWhiteSpace(voogd.Email))
                {
                    continue;
                }

                var voogdVervangingen = new Dictionary<string, string>(vervangingen)
                {
                    { "Voornaam", voogd.Voornaam ?? string.Empty }
                };
                try
                {
                    await emailService.SendTemplateEmailAsync(
                   "AnnuleringWedstrijdVoogd",
                   voogd.Email,
                   voogdVervangingen);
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

            TempData["Success"] = "Je inschrijving is geannuleerd.";

            return RedirectToAction(nameof(MijnWedstrijden));
        }

    }
}