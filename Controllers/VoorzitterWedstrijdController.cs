using Microsoft.AspNetCore.Mvc;
using Zwemclub.Services.EmailService;
using Zwemclub.ViewModels.VoorzitterWedstrijdViewModels;

namespace Zwemclub.Controllers
{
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
                { "WedstrijdNaam", wedstrijd.Naam },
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
                        "NieuweWedstrijd",
                        trainer.Email,
                        vervangingen
                    );

                    aantalVerzonden++;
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
    }
}
