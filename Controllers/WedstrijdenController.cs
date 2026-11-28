using Zwemclub.ViewModels.Wedstrijden;

namespace Zwemclub.Controllers
{
    [AllowAnonymous]
    public class WedstrijdenController(ZwemclubContext context, ILogger<WedstrijdenController> logger) : Controller
    {
        public async Task<IActionResult> Index(int? jaar)
        {
            int huidigJaar = DateTime.Today.Year;
            int gekozenJaar = jaar ?? huidigJaar;

            var model = new WedstrijdOverzichtViewModel
            {
                GekozenJaar = gekozenJaar,
                Jaren = [huidigJaar]
            };

            try
            {
                // Alle jaren waarin wedstrijden zijn (voor de filter)
                var jaren = await context.Set<Wedstrijd>()
                    .Where(w => !w.IsVerwijderd)
                    .Select(w => w.Datum.Year)
                    .Distinct()
                    .ToListAsync();

                if (!jaren.Contains(huidigJaar)) jaren.Add(huidigJaar);
                model.Jaren = jaren.OrderByDescending(j => j).ToList();

                model.Wedstrijden = await context.Set<Wedstrijd>()
                    .Where(w => !w.IsVerwijderd && w.Datum.Year == gekozenJaar)
                    .OrderBy(w => w.Datum)
                    .Select(w => new WedstrijdItemViewModel
                    {
                        Id = w.Id,
                        Naam = w.Naam,
                        Datum = w.Datum,
                        Plaats = w.Plaats.Naam + ", " + w.Plaats.Gemeente,
                        UrlWedstrijd = w.UrlWedstrijd,
                        Reeksen = w.Reeksen
                            .Where(r => !r.IsVerwijderd)
                            .OrderBy(r => r.Startuur)
                            .Select(r => new ReeksViewModel
                            {
                                Naam = r.ReeksType.Naam,
                                Geslacht = r.Geslacht.Naam,
                                Startuur = r.Startuur,
                                // Alleen definitief bevestigde, niet-geannuleerde inschrijvingen
                                Deelnemers = r.Inschrijvingen
                                    .Where(i => !i.IsVerwijderd
                                             && i.DatumDefinitief != null
                                             && i.DatumAnnulatie == null)
                                    .OrderBy(i => i.Zwemmer.Naam)
                                    .ThenBy(i => i.Zwemmer.Voornaam)
                                    .Select(i => new DeelnemerViewModel
                                    {
                                        Voornaam = i.Zwemmer.Voornaam ?? "",
                                        Naam = i.Zwemmer.Naam ?? "",
                                        Tijd = i.BehaaldeTijd,
                                        Plaats = i.BehaaldePlaats
                                    })
                                    .ToList()
                            })
                            .ToList()
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Database niet bereikbaar: pagina toch tonen, maar leeg
                logger.LogError(ex, "Wedstrijden konden niet geladen worden.");
                model.Wedstrijden = [];
            }

            return View(model);
        }
    }
}