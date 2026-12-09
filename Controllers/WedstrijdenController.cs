using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Models;
using Zwemclub.Services.EmailService;
using Zwemclub.ViewModels;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Zwemmer,Kind")]
    public class WedstrijdenController(
        UserManager<CustomUser> userManager,
        IUnitOfWork unitOfWork,
        IEmailService emailService) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var wedstrijden = await unitOfWork.Wedstrijden.GetAllAsync();
            return View(wedstrijden);
        }

        [HttpGet]
        public async Task<IActionResult> MijnWedstrijden()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var dbWedstrijden = await unitOfWork.InschrijvingWedstrijden
                .GetWedstrijdenVoorZwemmerAsync(user.Id);

            var isHardcoded = dbWedstrijden.Count == 0;
            var wedstrijden = await GetAlleDeelnamesVoorUserAsync(user);

            var vandaag = DateOnly.FromDateTime(DateTime.Today);
            var volledigeNaam = $"{user.Voornaam} {user.Naam}".Trim();

            var vm = new MijnWedstrijdenViewModel
            {
                ZwemmerNaam = string.IsNullOrWhiteSpace(volledigeNaam)
                    ? (user.Email ?? "Zwemmer")
                    : volledigeNaam,
                ZwemmerEmail = user.Email ?? string.Empty,
                IsHardcodedVoorAccount = isHardcoded,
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

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var alleDeelnames = await GetAlleDeelnamesVoorUserAsync(user);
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

            var dbWedstrijden = await unitOfWork.InschrijvingWedstrijden
                .GetWedstrijdenVoorZwemmerAsync(user.Id);
            var isHardcoded = dbWedstrijden.Count == 0;

            var alleDeelnames = await GetAlleDeelnamesVoorUserAsync(user);
            var deelname = alleDeelnames.FirstOrDefault(d => d.InschrijvingId == inschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Deze inschrijving kon niet worden gevonden.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (deelname.IsGeannuleerd)
            {
                TempData["Error"] = "Een geannuleerde inschrijving kan niet meer bevestigd worden.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            if (deelname.IsDefinitiefBevestigd)
            {
                TempData["Error"] = "Deze inschrijving is al definitief bevestigd.";
                return RedirectToAction(nameof(MijnWedstrijden));
            }

            var bevestigingsdatum = DateTime.Now;

            if (!isHardcoded)
            {
                var inschrijving = await unitOfWork.InschrijvingWedstrijden.GetByIdAsync(inschrijvingId);
                if (inschrijving is null || inschrijving.ZwemmerId != user.Id || inschrijving.IsVerwijderd)
                    return NotFound();

                if (inschrijving.DatumAnnulatie != null)
                {
                    TempData["Error"] = "Een geannuleerde inschrijving kan niet meer bevestigd worden.";
                    return RedirectToAction(nameof(MijnWedstrijden));
                }

                inschrijving.DatumDefinitief = bevestigingsdatum;
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                SlaBevestigdTestItemOp(inschrijvingId, bevestigingsdatum);
            }

            TempData["Success"] = $"Je deelname aan '{deelname.WedstrijdNaam}' ({deelname.Reeks}) is definitief bevestigd.";
            return RedirectToAction(nameof(MijnWedstrijden));
        }

        [HttpGet]
        public async Task<IActionResult> Annuleren(int inschrijvingId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var alleDeelnames = await GetAlleDeelnamesVoorUserAsync(user);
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
        public async Task<IActionResult> Annuleren(AnnuleerInschrijvingViewModel model)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return Challenge();

            var dbWedstrijden = await unitOfWork.InschrijvingWedstrijden
                .GetWedstrijdenVoorZwemmerAsync(user.Id);
            var isHardcoded = dbWedstrijden.Count == 0;

            var alleDeelnames = await GetAlleDeelnamesVoorUserAsync(user);
            var deelname = alleDeelnames.FirstOrDefault(d => d.InschrijvingId == model.InschrijvingId);

            if (deelname is null)
            {
                TempData["Error"] = "Inschrijving niet gevonden.";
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

            if (!ModelState.IsValid)
            {
                model.WedstrijdNaam = deelname.WedstrijdNaam;
                model.Datum = deelname.Datum;
                model.Reeks = deelname.Reeks;
                model.Locatie = deelname.Locatie;
                return View(model);
            }

            var annulatiedatum = DateTime.Now;
            var reden = model.AnnulatieReden.Trim();

            if (!isHardcoded)
            {
                var inschrijving = await unitOfWork.InschrijvingWedstrijden.GetByIdAsync(model.InschrijvingId);
                if (inschrijving is null || inschrijving.ZwemmerId != user.Id || inschrijving.IsVerwijderd)
                    return NotFound();

                if (inschrijving.DatumDefinitief != null)
                {
                    TempData["Error"] = "Een definitieve inschrijving kan niet meer zelfstandig geannuleerd worden.";
                    return RedirectToAction(nameof(MijnWedstrijden));
                }

                inschrijving.DatumAnnulatie = annulatiedatum;
                inschrijving.RedenAnnulatie = reden;
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                SlaGeannuleerdTestItemOp(model.InschrijvingId, annulatiedatum, reden);
            }

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var zwemmerNaam = $"{user.Voornaam} {user.Naam}".Trim();
                if (string.IsNullOrWhiteSpace(zwemmerNaam))
                    zwemmerNaam = user.Email;

                var vervangingen = new Dictionary<string, string>
                {
                    { "ZwemmerNaam", zwemmerNaam },
                    { "WedstrijdNaam", deelname.WedstrijdNaam },
                    { "WedstrijdDatum", deelname.Datum.ToString("dd-MM-yyyy") },
                    { "Reeks", deelname.Reeks },
                    { "Locatie", deelname.Locatie },
                    { "AnnuleringDatum", annulatiedatum.ToString("dd-MM-yyyy HH:mm") },
                    { "Reden", reden }
                };

                await emailService.SendTemplateEmailAsync(
                    "Annulering WedstrijdInschrijving",
                    user.Email!,
                    vervangingen
                );
            }

            TempData["Success"] = isHardcoded
                ? "Test-inschrijving is geannuleerd en de bevestigingsmail is verstuurd via MailPit."
                : "Je inschrijving is geannuleerd en er is een bevestigingsmail verstuurd.";

            return RedirectToAction(nameof(MijnWedstrijden));
        }

        private async Task<List<WedstrijdDeelnameItemViewModel>> GetAlleDeelnamesVoorUserAsync(CustomUser user)
        {
            var dbWedstrijden = await unitOfWork.InschrijvingWedstrijden
                .GetWedstrijdenVoorZwemmerAsync(user.Id);

            var deelnames = dbWedstrijden.Count > 0
                ? dbWedstrijden
                : GetHardcodedWedstrijdenVoorAccount(user);

            var geannuleerdeTestItems = LeesGeannuleerdeTestItems();
            var bevestigdeTestItems = LeesBevestigdeTestItems();

            foreach (var item in deelnames)
            {
                if (!item.InschrijvingId.HasValue)
                    continue;

                if (geannuleerdeTestItems.TryGetValue(item.InschrijvingId.Value, out var testAnnulering))
                {
                    item.IsGeannuleerd = true;
                    item.Status = InschrijvingStatusType.Geannuleerd;
                    item.DatumAnnulatie = testAnnulering.DatumAnnulatie;
                    item.AnnulatieReden = testAnnulering.Reden;
                }
                else if (bevestigdeTestItems.Contains(item.InschrijvingId.Value))
                {
                    item.IsDefinitiefBevestigd = true;
                    item.Status = InschrijvingStatusType.Bevestigd;
                }
            }

            return deelnames;
        }

        private Dictionary<int, (DateTime DatumAnnulatie, string Reden)> LeesGeannuleerdeTestItems()
        {
            var resultaat = new Dictionary<int, (DateTime, string)>();
            if (TempData.Peek("GeannuleerdeTestInschrijvingen") is string raw && !string.IsNullOrWhiteSpace(raw))
            {
                foreach (var entry in raw.Split("||", StringSplitOptions.RemoveEmptyEntries))
                {
                    var parts = entry.Split("::", 3);
                    if (parts.Length == 3 &&
                        int.TryParse(parts[0], out var id) &&
                        DateTime.TryParse(parts[1], out var datum))
                    {
                        resultaat[id] = (datum, parts[2]);
                    }
                }
            }
            return resultaat;
        }

        private void SlaGeannuleerdTestItemOp(int inschrijvingId, DateTime datumAnnulatie, string reden)
        {
            var items = LeesGeannuleerdeTestItems();
            items[inschrijvingId] = (datumAnnulatie, reden);

            var serialized = string.Join("||", items.Select(kvp =>
                $"{kvp.Key}::{kvp.Value.DatumAnnulatie:O}::{kvp.Value.Reden.Replace("||", " ").Replace("::", " ")}"));

            TempData["GeannuleerdeTestInschrijvingen"] = serialized;
        }

        private HashSet<int> LeesBevestigdeTestItems()
        {
            var resultaat = new HashSet<int>();
            if (TempData.Peek("BevestigdeTestInschrijvingen") is string raw && !string.IsNullOrWhiteSpace(raw))
            {
                foreach (var entry in raw.Split("||", StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(entry, out var id))
                    {
                        resultaat.Add(id);
                    }
                }
            }
            return resultaat;
        }

        private void SlaBevestigdTestItemOp(int inschrijvingId, DateTime datumDefinitief)
        {
            var items = LeesBevestigdeTestItems();
            items.Add(inschrijvingId);
            TempData["BevestigdeTestInschrijvingen"] = string.Join("||", items);
        }

        public static List<WedstrijdDeelnameItemViewModel> GetHardcodedWedstrijdenVoorAccount(CustomUser user)
        {
            var vandaag = DateOnly.FromDateTime(DateTime.Today);
            var uniekNummerKey = (user.UniekNummer ?? string.Empty).Trim().ToUpperInvariant();
            var emailKey = (user.Email ?? string.Empty).Trim().ToLowerInvariant();

            var opUniekNummer = new Dictionary<string, List<WedstrijdDeelnameItemViewModel>>
            {
                ["ZC-9908"] =
                [
                    new()
                    {
                        InschrijvingId = 3001,
                        WedstrijdId = 301,
                        WedstrijdNaam = "Jeugdtrofee Vosselaar",
                        Datum = vandaag.AddDays(18),
                        DeadlineInschrijven = DateTime.Today.AddDays(10),
                        Startuur = "09:30",
                        Reeks = "50 meter vrije slag",
                        Locatie = "Zwembad Vosselaar",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 3002,
                        WedstrijdId = 302,
                        WedstrijdNaam = "Kempen Jeugdmeeting",
                        Datum = vandaag.AddDays(38),
                        DeadlineInschrijven = DateTime.Today.AddDays(28),
                        Startuur = "13:00",
                        Reeks = "100 meter schoolslag",
                        Locatie = "Zwembad Turnhout",
                        Status = InschrijvingStatusType.Bevestigd,
                        IsDefinitiefBevestigd = true
                    },
                    new()
                    {
                        InschrijvingId = 3003,
                        WedstrijdId = 303,
                        WedstrijdNaam = "Voorjaarsmeeting Zwemclub",
                        Datum = vandaag.AddDays(52),
                        DeadlineInschrijven = DateTime.Today.AddDays(40),
                        Startuur = "10:15",
                        Reeks = "50 meter rugslag",
                        Locatie = "Sportoase Leuven",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    }
                ]
            };

            if (!string.IsNullOrEmpty(uniekNummerKey) && opUniekNummer.TryGetValue(uniekNummerKey, out var wedstrijdenOpNummer))
            {
                return wedstrijdenOpNummer;
            }

            var accountSpecifiek = new Dictionary<string, List<WedstrijdDeelnameItemViewModel>>
            {
                ["zwemmer@zwemclub.example"] =
                [
                    new()
                    {
                        InschrijvingId = 1001,
                        WedstrijdId = 101,
                        WedstrijdNaam = "Wintermeeting Zwemclub",
                        Datum = vandaag.AddDays(14),
                        DeadlineInschrijven = DateTime.Today.AddDays(7),
                        Startuur = "10:00",
                        Reeks = "50 meter vrije slag",
                        Locatie = "Zwembad Vosselaar",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 1002,
                        WedstrijdId = 102,
                        WedstrijdNaam = "Krokus Zwemtrofee",
                        Datum = vandaag.AddDays(35),
                        DeadlineInschrijven = DateTime.Today.AddDays(25),
                        Startuur = "13:30",
                        Reeks = "100 meter schoolslag",
                        Locatie = "Sportoase Leuven",
                        Status = InschrijvingStatusType.Bevestigd,
                        IsDefinitiefBevestigd = true
                    },
                    new()
                    {
                        InschrijvingId = 1003,
                        WedstrijdId = 103,
                        WedstrijdNaam = "Kempen Sprint Cup",
                        Datum = vandaag.AddDays(10),
                        DeadlineInschrijven = DateTime.Today.AddDays(4),
                        Startuur = "09:00",
                        Reeks = "50 meter vlinderslag",
                        Locatie = "Zwembad Turnhout",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 1004,
                        WedstrijdId = 104,
                        WedstrijdNaam = "Paastrofee Antwerpen",
                        Datum = vandaag.AddDays(42),
                        DeadlineInschrijven = DateTime.Today.AddDays(30),
                        Startuur = "11:15",
                        Reeks = "200 meter wisselslag",
                        Locatie = "Wezenberg Antwerpen",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 1005,
                        WedstrijdId = 105,
                        WedstrijdNaam = "Lente-estafette Meeting",
                        Datum = vandaag.AddDays(56),
                        DeadlineInschrijven = DateTime.Today.AddDays(44),
                        Startuur = "14:30",
                        Reeks = "100 meter rugslag",
                        Locatie = "Zwembad Geel",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 1006,
                        WedstrijdId = 106,
                        WedstrijdNaam = "Zomeropening Zwemclub",
                        Datum = vandaag.AddDays(70),
                        DeadlineInschrijven = DateTime.Today.AddDays(58),
                        Startuur = "10:30",
                        Reeks = "100 meter vrije slag",
                        Locatie = "Zwembad Vosselaar",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 1007,
                        WedstrijdId = 100,
                        WedstrijdNaam = "Zwemclub herfstmeeting",
                        Datum = new DateOnly(2026, 11, 15),
                        DeadlineInschrijven = new DateTime(2026, 11, 8, 20, 0, 0),
                        Startuur = "10:00",
                        Reeks = "50 meter vrije slag",
                        Locatie = "Sportoase Leuven",
                        Status = InschrijvingStatusType.Bevestigd,
                        IsDefinitiefBevestigd = true
                    }
                ],
                ["zwemmertest@test.com"] =
                [
                    new()
                    {
                        InschrijvingId = 2001,
                        WedstrijdId = 201,
                        WedstrijdNaam = "Nieuwjaarsmeeting Zwemclub",
                        Datum = vandaag.AddDays(21),
                        DeadlineInschrijven = DateTime.Today.AddDays(12),
                        Startuur = "09:30",
                        Reeks = "50 meter vrije slag",
                        Locatie = "Zwembad Vosselaar",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 2002,
                        WedstrijdId = 202,
                        WedstrijdNaam = "Voorjaarsbeker",
                        Datum = vandaag.AddDays(49),
                        DeadlineInschrijven = DateTime.Today.AddDays(38),
                        Startuur = "14:00",
                        Reeks = "100 meter schoolslag",
                        Locatie = "Sportoase Leuven",
                        Status = InschrijvingStatusType.Bevestigd,
                        IsDefinitiefBevestigd = true
                    },
                    new()
                    {
                        InschrijvingId = 2003,
                        WedstrijdId = 203,
                        WedstrijdNaam = "Kempen Sprint Cup",
                        Datum = vandaag.AddDays(10),
                        DeadlineInschrijven = DateTime.Today.AddDays(4),
                        Startuur = "09:00",
                        Reeks = "50 meter vlinderslag",
                        Locatie = "Zwembad Turnhout",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 2004,
                        WedstrijdId = 204,
                        WedstrijdNaam = "Paastrofee Antwerpen",
                        Datum = vandaag.AddDays(42),
                        DeadlineInschrijven = DateTime.Today.AddDays(30),
                        Startuur = "11:15",
                        Reeks = "200 meter wisselslag",
                        Locatie = "Wezenberg Antwerpen",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 2005,
                        WedstrijdId = 205,
                        WedstrijdNaam = "Lente-estafette Meeting",
                        Datum = vandaag.AddDays(56),
                        DeadlineInschrijven = DateTime.Today.AddDays(44),
                        Startuur = "14:30",
                        Reeks = "100 meter rugslag",
                        Locatie = "Zwembad Geel",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    },
                    new()
                    {
                        InschrijvingId = 2006,
                        WedstrijdId = 206,
                        WedstrijdNaam = "Zomeropening Zwemclub",
                        Datum = vandaag.AddDays(70),
                        DeadlineInschrijven = DateTime.Today.AddDays(58),
                        Startuur = "10:30",
                        Reeks = "100 meter vrije slag",
                        Locatie = "Zwembad Vosselaar",
                        Status = InschrijvingStatusType.Ingeschreven,
                        IsDefinitiefBevestigd = false
                    }
                ]
            };

            if (!string.IsNullOrEmpty(emailKey) && accountSpecifiek.TryGetValue(emailKey, out var eigenWedstrijden))
            {
                return eigenWedstrijden;
            }

            return [];
        }
    }
}