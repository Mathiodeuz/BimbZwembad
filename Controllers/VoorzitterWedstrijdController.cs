using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Zwemclub.Services.EmailService;
using Zwemclub.ViewModels.VoorzitterWedstrijdViewModels;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class VoorzitterWedstrijdController(
       IUnitOfWork unitOfWork,
       IEmailService emailService,
       ILogger<VoorzitterWedstrijdController> logger) : Controller
    {
        public async Task<IActionResult> Index(string? zoekterm, int? geselecteerdJaar)
        {
            var wedstrijden = (await unitOfWork.Wedstrijden.GetAlleWedstrijdenAsync())
        .ToList();

            // Beschikbare jaren ophalen voordat we filteren.
            var beschikbareJaren = wedstrijden
                .Select(w => w.Datum.Year)
                .Distinct()
                .OrderBy(j => j)
                .ToList();

            // Filteren op jaar.
            if (geselecteerdJaar.HasValue)
            {
                wedstrijden = wedstrijden
                    .Where(w => w.Datum.Year == geselecteerdJaar.Value)
                    .ToList();
            }

            // Filteren op wedstrijdnaam.
            if (!string.IsNullOrWhiteSpace(zoekterm))
            {
                wedstrijden = wedstrijden
                    .Where(w => w.Naam.Contains(
                        zoekterm,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var model = new WedstrijdIndexViewModel
            {
                Zoekterm = zoekterm,
                GeselecteerdJaar = geselecteerdJaar,
                BeschikbareJaren = beschikbareJaren,

                WedstrijdenPerJaar = wedstrijden
                    .GroupBy(w => w.Datum.Year)
                    .OrderBy(g => g.Key)
                    .Select(g => new WedstrijdPerJaarViewModel
                    {
                        Jaar = g.Key,
                        Wedstrijden = g.OrderBy(w => w.Datum)
                            .Select(w => new WedstrijdOverzichtViewModel
                            {
                                Id = w.Id,
                                Naam = w.Naam,
                                Datum = w.Datum,
                                PlaatsNaam = w.Plaats.Naam,
                                DeadlineInschrijven = w.DeadlineInschrijven
                            }).ToList()
                    }).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Aanmaken()
        {
            return View(new WedstrijdAanmakenViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Aanmaken(WedstrijdAanmakenViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var plaats = new Plaats
            {
                Naam = model.PlaatsNaam,
                Straat = model.Straat,
                HuisNummer = model.HuisNummer,
                Postcode = model.Postcode,
                Gemeente = model.Gemeente,
                Land = model.Land,
                IsVerwijderd = false
            };

            var wedstrijd = new Wedstrijd
            {
                Naam = model.Naam,
                Datum = model.Datum!.Value,
                DeadlineInschrijven = model.DeadlineInschrijven!.Value,
                UrlWedstrijd = model.UrlWedstrijd,
                Plaats = plaats,
                IsVerwijderd = false
            };

            await unitOfWork.Plaatsen.AddAsync(plaats);
            await unitOfWork.Wedstrijden.AddAsync(wedstrijd);

            await unitOfWork.SaveChangesAsync();

            // Trainers ophalen
            var trainers = await unitOfWork.Gebruikers.GetByRolAsync("Trainer");

            // E-mailgegevens voorbereiden
            var vervangingen = new Dictionary<string, string>
            {
                
                { "Wedstrijd", wedstrijd.Naam },
                { "WedstrijdDatum", wedstrijd.Datum.ToString("dd-MM-yyyy") },
                { "DeadlineInschrijven", wedstrijd.DeadlineInschrijven.ToString("dd-MM-yyyy HH:mm") },
                { "Locatie", plaats.Naam },
                { "Adres", $"{plaats.Straat} {plaats.HuisNummer}, {plaats.Postcode} {plaats.Gemeente}, {plaats.Land}" },
                { "WedstrijdUrl", wedstrijd.UrlWedstrijd ?? "Geen wedstrijd-URL beschikbaar" }
            };

            int aantalVerzonden = 0;
            int aantalMislukt = 0;

            foreach (var trainer in trainers.Where(t => t.IsActief))
            {
                if (string.IsNullOrWhiteSpace(trainer.Email))
                {
                    aantalMislukt++;
                    continue;
                }

                try
                {
                    await emailService.SendTemplateEmailAsync(
                        "TrainerWedstrijdNotificatie",
                        trainer.Email,
                        vervangingen
                    );

                    aantalVerzonden++;
                }
                catch (InvalidOperationException ex)
                {
                    aantalMislukt++;

                    logger.LogError(
                        ex,
                        "Validatiefout in e-mailsjabloon voor trainer {TrainerId}.",
                        trainer.Id
                    );
                }
                catch (Exception ex)
                {
                    aantalMislukt++;

                    logger.LogError(
                        ex,
                        "E-mail voor nieuwe wedstrijd kon niet verstuurd worden naar trainer {TrainerId}.",
                        trainer.Id
                    );
                }
            }



            if (aantalMislukt > 0)
            {
                TempData["Waarschuwing"] =
                    $"De wedstrijd is opgeslagen. {aantalVerzonden} trainer(s) werden geïnformeerd. " +
                    $"Bij {aantalMislukt} trainer(s) kon geen e-mail verstuurd worden.";
            }
            else
            {
                TempData["Info"] =
                    $"Alle {aantalVerzonden} actieve trainer(s) werden geïnformeerd.";
            }

            TempData["Succes"] = "De wedstrijd werd succesvol toegevoegd.";

            return RedirectToAction(nameof(Index));
        }

        private async Task VulDropdownsAsync(WedstrijdReeksAanmakenViewModel model)
        {
            var reeksTypes = await unitOfWork.ReeksTypes.GetAllAsync();
            var geslachten = await unitOfWork.Geslachten.GetAllAsync();

            model.ReeksTypes = reeksTypes
                .Where(r => !r.IsVerwijderd)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Naam
                });

            model.Geslachten = geslachten
                .Where(g => !g.IsVerwijderd)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Naam
                });
        }

        [HttpGet]
        public async Task<IActionResult> Reeksen(int id)
        {
            var wedstrijd = await unitOfWork.Wedstrijden.GetByIdAsync(id);

            if (wedstrijd == null)
            {
                return NotFound();
            }

            var reeksen = await unitOfWork.WedstrijdReeksen.GetByWedstrijdAsync(id);

            var model = new WedstrijdReeksenViewModel
            {
                WedstrijdId = wedstrijd.Id,
                WedstrijdNaam = wedstrijd.Naam
            };

            foreach (var reeks in reeksen)
            {
                var aantalInschrijvingen =
                    await unitOfWork.WedstrijdReeksen.GetAantalInschrijvingenAsync(reeks.Id);

                model.Reeksen.Add(new WedstrijdReeksOverzichtViewModel
                {
                    Id = reeks.Id,
                    ReeksType = reeks.ReeksType.Naam,
                    Geslacht = reeks.Geslacht.Naam,
                    Startuur = reeks.Startuur,
                    MaxAantalInschrijvingen = reeks.MaxAantalInschrijvingen,
                    AantalInschrijvingen = aantalInschrijvingen
                });
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ReeksAanmaken(int wedstrijdId)
        {
            var wedstrijd = await unitOfWork.Wedstrijden.GetByIdAsync(wedstrijdId);

            if (wedstrijd == null)
            {
                return NotFound();
            }

            var model = new WedstrijdReeksAanmakenViewModel
            {
                WedstrijdId = wedstrijd.Id
            };

            await VulDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReeksAanmaken(WedstrijdReeksAanmakenViewModel model)
        {
            // Controleren of de wedstrijd bestaat.
            var wedstrijd = await unitOfWork.Wedstrijden.GetByIdAsync(model.WedstrijdId);

            if (wedstrijd == null)
            {
                return NotFound();
            }

            // Controleren of het gekozen reekstype bestaat en actief is.
            var reeksTypes = await unitOfWork.ReeksTypes.GetAllAsync();

            if (!reeksTypes.Any(r =>
                r.Id == model.ReeksTypeId && !r.IsVerwijderd))
            {
                ModelState.AddModelError(
                    nameof(model.ReeksTypeId),
                    "Het geselecteerde reekstype is ongeldig."
                );
            }

            // Controleren of het gekozen geslacht bestaat en actief is.
            var geslachten = await unitOfWork.Geslachten.GetAllAsync();

            if (!geslachten.Any(g =>
                g.Id == model.GeslachtId && !g.IsVerwijderd))
            {
                ModelState.AddModelError(
                    nameof(model.GeslachtId),
                    "Het geselecteerde geslacht is ongeldig."
                );
            }

            if (!ModelState.IsValid)
            {
                await VulDropdownsAsync(model);
                return View(model);
            }

            var reeks = new WedstrijdReeks
            {
                WedstrijdId = model.WedstrijdId,
                ReeksTypeId = model.ReeksTypeId!.Value,
                GeslachtId = model.GeslachtId!.Value,
                Startuur = model.Startuur,
                MaxAantalInschrijvingen = model.MaxAantalInschrijvingen!.Value,
                IsVerwijderd = false
            };

            await unitOfWork.WedstrijdReeksen.AddAsync(reeks);
            await unitOfWork.SaveChangesAsync();

            TempData["Succes"] = "De reeks werd succesvol toegevoegd.";

            return RedirectToAction(
                nameof(Reeksen),
                new { id = model.WedstrijdId }
            );
        }

        [HttpGet]
        public async Task<IActionResult> ReeksBewerken(int id)
        {
            var reeks = await unitOfWork.WedstrijdReeksen.GetByIdAsync(id);

            if (reeks == null)
            {
                return NotFound();
            }

            var model = new WedstrijdReeksAanmakenViewModel
            {
                Id = reeks.Id,
                WedstrijdId = reeks.WedstrijdId,
                ReeksTypeId = reeks.ReeksTypeId,
                GeslachtId = reeks.GeslachtId,
                Startuur = reeks.Startuur,
                MaxAantalInschrijvingen = reeks.MaxAantalInschrijvingen
            };

            await VulDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReeksBewerken(WedstrijdReeksAanmakenViewModel model)
        {
            var reeks = await unitOfWork.WedstrijdReeksen.GetByIdAsync(model.Id);

            if (reeks == null)
            {
                return NotFound();
            }

            // Het wedstrijd-ID halen we uit de bestaande reeks.
            model.WedstrijdId = reeks.WedstrijdId;

            // Controleren of het reekstype bestaat en actief is.
            var reeksTypes = await unitOfWork.ReeksTypes.GetAllAsync();

            if (!reeksTypes.Any(r =>
                r.Id == model.ReeksTypeId && !r.IsVerwijderd))
            {
                ModelState.AddModelError(
                    nameof(model.ReeksTypeId),
                    "Het geselecteerde reekstype is ongeldig."
                );
            }

            // Controleren of het geslacht bestaat en actief is.
            var geslachten = await unitOfWork.Geslachten.GetAllAsync();

            if (!geslachten.Any(g =>
                g.Id == model.GeslachtId && !g.IsVerwijderd))
            {
                ModelState.AddModelError(
                    nameof(model.GeslachtId),
                    "Het geselecteerde geslacht is ongeldig."
                );
            }

            // Huidige actieve inschrijvingen ophalen.
            var aantalInschrijvingen =
                await unitOfWork.WedstrijdReeksen.GetAantalInschrijvingenAsync(reeks.Id);

            // Capaciteit mag niet lager zijn dan het huidige aantal inschrijvingen.
            if (model.MaxAantalInschrijvingen.HasValue &&
                model.MaxAantalInschrijvingen.Value < aantalInschrijvingen)
            {
                ModelState.AddModelError(
                    nameof(model.MaxAantalInschrijvingen),
                    $"Er zijn momenteel {aantalInschrijvingen} actieve inschrijvingen. " +
                    "De capaciteit mag niet lager zijn."
                );
            }

            if (!ModelState.IsValid)
            {
                await VulDropdownsAsync(model);
                return View(model);
            }

            // Bestaande reeks aanpassen.
            reeks.ReeksTypeId = model.ReeksTypeId!.Value;
            reeks.GeslachtId = model.GeslachtId!.Value;
            reeks.Startuur = model.Startuur;
            reeks.MaxAantalInschrijvingen = model.MaxAantalInschrijvingen!.Value;

            unitOfWork.WedstrijdReeksen.Update(reeks);

            await unitOfWork.SaveChangesAsync();

            TempData["Succes"] = "De reeks werd succesvol aangepast.";

            return RedirectToAction(
                nameof(Reeksen),
                new { id = reeks.WedstrijdId }
            );
        }
    }
}
