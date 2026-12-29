using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Zwemclub.Data.UnitOfWork;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.GebruikerVerwijderService;
using Zwemclub.Services.RegistratieService;
using Zwemclub.Utils;
using Zwemclub.ViewModels.AccountViewModels;
using Zwemclub.ViewModels.Gebruiker;

namespace Zwemclub.Controllers
{
    
    public class AccountController(UserManager<CustomUser> userManager,
        SignInManager<CustomUser> signInManager,
        IRegistratieService registratieService,
        IWebHostEnvironment environment,
        IEmailService emailService,
        IGebruikerVerwijderService gebruikerVerwijderService,
        IUnitOfWork unitOfWork) : Controller
    {
        private const string SessieSleutel = "Registratie";

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            var invoer = model.Email.Trim();

            var user = await userManager.FindByEmailAsync(invoer)
                       ?? await userManager.FindByNameAsync(invoer)
                       ?? await userManager.Users.FirstOrDefaultAsync(u =>
                           u.UniekNummer != null &&
                           u.UniekNummer.ToUpper() == invoer.ToUpper());

            if (user is null)
            {
                ModelState.AddModelError("", "Account niet gevonden.");
                return View(model);
            }

            if (!user.IsActief || user.IsVerwijderd == true)
            {
                ModelState.AddModelError("", "Dit account is gedeactiveerd.");
                return View(model);
            }

            


            var result = await signInManager.CheckPasswordSignInAsync(
                user, model.Wachtwoord, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", result.IsLockedOut
                    ? "Te veel mislukte pogingen. Probeer later opnieuw."
                    : "Onjuist wachtwoord.");
                return View(model);
            }

            await signInManager.SignInAsync(user, isPersistent: false);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return await RedirectNaarDashboard(user);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        
        private async Task<IActionResult> RedirectNaarDashboard(CustomUser user)
        {
            var rollen = await userManager.GetRolesAsync(user);

            if (rollen.Contains("Voorzitter")) return RedirectToAction("Index", "Beheer");
            if (rollen.Contains("Trainer")) return RedirectToAction("Dashboard", "Trainer");
            if(rollen.Contains("Zwemmer")) return RedirectToAction("MijnWedstrijden", "Wedstrijden");
            if (rollen.Contains("Kind")) return RedirectToAction("MijnWedstrijden", "Wedstrijden");
            if (rollen.Contains("Ouder")) return RedirectToAction("Index", "Kinderen");
            return RedirectToAction("Index", "Home");
           
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult KiesRol() => View();

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register(string rol)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            if (rol is not ("Zwemmer" or "Ouder" or "Kind"))
                return RedirectToAction(nameof(KiesRol));

            var bestaandModel = HttpContext.Session
                .GetJson<RegistratieViewModel>(SessieSleutel);

            if (bestaandModel is not null && bestaandModel.Rol == rol)
            {
                return View(bestaandModel);
            }

            return View(new RegistratieViewModel { Rol = rol });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistratieViewModel model)
        {
            if (model.Rol is not ("Zwemmer" or "Ouder" or "Kind"))
                return RedirectToAction(nameof(KiesRol));

            var bestaandModel = HttpContext.Session
                .GetJson<RegistratieViewModel>(SessieSleutel);

            if (model.ProfielFoto is null &&
                bestaandModel?.Rol == model.Rol)
            {
                model.ProfielFotoPad = bestaandModel.ProfielFotoPad;
            }

            var isKind = string.Equals(
                model.Rol,
                "Kind",
                StringComparison.OrdinalIgnoreCase);

            if (model.Rol is "Zwemmer" or "Kind" &&
                model.Geboortedatum is null)
            {
                ModelState.AddModelError(
                    nameof(model.Geboortedatum),
                    isKind
                        ? "Geboortedatum is verplicht voor een kind."
                        : "Geboortedatum is verplicht voor een zwemmer.");
            }

            if (!isKind && string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "E-mailadres is verplicht.");
            }

            if (!string.IsNullOrWhiteSpace(model.Email) &&
                await userManager.FindByEmailAsync(model.Email) is not null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Dit e-mailadres is al in gebruik.");
            }

            if (model.ProfielFoto is not null &&
                model.ProfielFoto.Length > 0)
            {
                var foto = model.ProfielFoto;

                var toegestaneExtensies = new[]
                {
            ".jpg", ".jpeg", ".png", ".webp"
        };

                var extensie = Path.GetExtension(foto.FileName)
                    .ToLowerInvariant();

                if (foto.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        nameof(model.ProfielFoto),
                        "De afbeelding mag maximaal 5 MB groot zijn.");
                }
                else if (!toegestaneExtensies.Contains(extensie))
                {
                    ModelState.AddModelError(
                        nameof(model.ProfielFoto),
                        "Gebruik een JPG, PNG of WEBP afbeelding.");
                }
                else
                {
                    var tijdelijkeMap = Path.Combine(
                        environment.ContentRootPath,
                        "App_Data",
                        "TempProfielFotos");

                    Directory.CreateDirectory(tijdelijkeMap);

                    var bestandsnaam = $"{Guid.NewGuid()}{extensie}";
                    var bestandspad = Path.Combine(
                        tijdelijkeMap,
                        bestandsnaam);

                    using (var stream = new FileStream(
                        bestandspad,
                        FileMode.Create))
                    {
                        await foto.CopyToAsync(stream);
                    }

                    model.ProfielFotoPad = bestandspad;
                }
            }

            var testUser = new CustomUser
            {
                UserName = !string.IsNullOrWhiteSpace(model.Email)
                    ? model.Email
                    : $"kind-{Guid.NewGuid():N}",

                Email = string.IsNullOrWhiteSpace(model.Email)
                    ? null
                    : model.Email
            };

            foreach (var validator in userManager.PasswordValidators)
            {
                var result = await validator.ValidateAsync(
                    userManager,
                    testUser,
                    model.Wachtwoord);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(
                            nameof(model.Wachtwoord),
                            error.Description);
                    }
                }
            }

            HttpContext.Session.SetJson(SessieSleutel, model);

            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            return RedirectToAction(nameof(Bevestig));
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Bevestig()
        {
            var model = HttpContext.Session.GetJson<RegistratieViewModel>(SessieSleutel);
            return model is null ? RedirectToAction(nameof(KiesRol)) : View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BevestigPost()
        {
            var model = HttpContext.Session.GetJson<RegistratieViewModel>(SessieSleutel);

            if (model is null)
                return RedirectToAction(nameof(KiesRol));

            if (!model.CanUsePicture.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.CanUsePicture),
                    "Maak een keuze over het gebruik van je foto's.");

                return View(nameof(Register), model);
            }

            var result = await registratieService.RegistreerAsync(model);

            if (!result.Succeeded)
            {
                foreach (var fout in result.Errors)
                {
                    ModelState.AddModelError("", fout.Code == "DuplicateEmail"
                        ? "Dit e-mailadres is al in gebruik."
                        : fout.Description);
                }

                return View(nameof(Register), model);
            }

            HttpContext.Session.Remove(SessieSleutel);

            var user = !string.IsNullOrWhiteSpace(model.Email)
                ? await userManager.FindByEmailAsync(model.Email)
                : await userManager.Users
                    .OrderByDescending(u => u.Id)
                    .FirstOrDefaultAsync(u =>
                        u.Voornaam == model.Voornaam &&
                        u.Naam == model.Naam);

            if (user is not null)
            {
                await signInManager.SignInAsync(user, isPersistent: false);
                return await RedirectNaarDashboard(user);
            }

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        public IActionResult GeenToegang() => RedirectToAction("ToegangGeweigerd", "Home");

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var model = new EditProfielViewModel
            {
                FederatieNummer = user.FederatieNummer ?? "",
                UniekNummer = user.UniekNummer,
                Voornaam = user.Voornaam ?? "",
                Naam = user.Naam ?? "",
                Email = user.Email ?? "",
                Telefoon = user.PhoneNumber,
                Geboortedatum = user.Geboortedatum,
                GeslachtId = user.GeslachtId,
                HuidigeProfielFoto = user.ProfielFoto,
                CanUsePicture = user.CanUsePictures
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfielViewModel model)
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            model.HuidigeProfielFoto = user.ProfielFoto;

            if (!ModelState.IsValid)
                return View(model);

            user.Voornaam = model.Voornaam;
            user.Naam = model.Naam;
            user.PhoneNumber = model.Telefoon;
            user.Geboortedatum = model.Geboortedatum;
            user.GeslachtId = model.GeslachtId;
            user.CanUsePictures = model.CanUsePicture == true;

            var emailResult = await userManager.SetEmailAsync(user, model.Email);

            if (!emailResult.Succeeded)
            {
                foreach (var error in emailResult.Errors)
                    ModelState.AddModelError(nameof(model.Email), error.Description);

                return View(model);
            }

            var usernameResult = await userManager.SetUserNameAsync(user, model.Email);

            if (!usernameResult.Succeeded)
            {
                foreach (var error in usernameResult.Errors)
                    ModelState.AddModelError(nameof(model.Email), error.Description);

                return View(model);
            }

            if (model.ProfielFotoUpload is not null &&
                model.ProfielFotoUpload.Length > 0)
            {
                var foto = model.ProfielFotoUpload;

                var toegestaneExtensies = new[]
                {
            ".jpg", ".jpeg", ".png", ".webp"
        };

                var extensie = Path.GetExtension(foto.FileName)
                    .ToLowerInvariant();

                if (foto.Length > 5 * 1024 * 1024 ||
                    !toegestaneExtensies.Contains(extensie))
                {
                    ModelState.AddModelError(
                        nameof(model.ProfielFotoUpload),
                        "De foto moet een JPG, PNG of WEBP zijn en maximaal 5 MB groot zijn.");

                    return View(model);
                }

                var uploadMap = Path.Combine(
                    environment.WebRootPath,
                    "uploads",
                    "profiel");

                Directory.CreateDirectory(uploadMap);

                var bestandsnaam = $"{Guid.NewGuid()}{extensie}";
                var bestandspad = Path.Combine(uploadMap, bestandsnaam);

                using (var stream = new FileStream(bestandspad, FileMode.Create))
                {
                    await foto.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(user.ProfielFoto))
                {
                    var oudPad = Path.Combine(
                        environment.WebRootPath,
                        user.ProfielFoto.TrimStart('/')
                            .Replace('/', Path.DirectorySeparatorChar));

                    if (System.IO.File.Exists(oudPad))
                        System.IO.File.Delete(oudPad);
                }

                user.ProfielFoto = $"/uploads/profiel/{bestandsnaam}";
            }

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError("", error.Description);

                model.HuidigeProfielFoto = user.ProfielFoto;
                return View(model);
            }

            await signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "Je profiel werd succesvol bijgewerkt.";

            return RedirectToAction(nameof(Profiel));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete()
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
                return Challenge();

            var result = await gebruikerVerwijderService.VerwijderGebruikerAsync(user);

            if (!result.Succeeded)
            {
                TempData["Error"] = "Er ging iets mis bij het verwijderen van je account.";
                return RedirectToAction(nameof(Edit));
            }

            var rollen = await userManager.GetRolesAsync(user);
            var roleResult = await userManager.RemoveFromRolesAsync(user, rollen);

            if (!roleResult.Succeeded)
            {
                TempData["Error"] = "De account werd aangepast, maar de rol kon niet worden verwijderd.";
                return RedirectToAction(nameof(Edit));
            }

            await signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profiel()
        {
            var userId = userManager.GetUserId(User);

            var user = await userManager.Users
                .Include(u => u.Geslacht)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
                return Challenge();

            var koppelingen = await unitOfWork.VoogdZwemmers.GetAllAsync();
            var heeftGekoppeldeOuder = koppelingen.Any(vz => vz.ZwemmerId == user.Id);

            var model = new ProfielViewModel
            {
                Voornaam = user.Voornaam ?? "",
                Naam = user.Naam ?? "",
                Email = user.Email ?? "",
                Telefoon = user.PhoneNumber,
                Geboortedatum = user.Geboortedatum,
                GeslachtsNaam = user.Geslacht?.Naam,
                UniekNummer = user.UniekNummer,
                FederatieNummer = user.FederatieNummer,
                ProfielFoto = user.ProfielFoto,
                CanUsePicture = user.CanUsePictures,
                HeeftGekoppeldeOuder = heeftGekoppeldeOuder
            };

            return View(model);
        }
        [Authorize(Roles = "Zwemmer")]
        [HttpGet]
        public async Task<IActionResult> OntkoppelOuder()
        {
            var zwemmer = await userManager.GetUserAsync(User);

            if (zwemmer is null || await userManager.IsInRoleAsync(zwemmer, "Kind"))
                return Forbid();

            var model = new OntkoppelOuderViewModel();

            await VulGekoppeldeOudersAsync(model, zwemmer.Id);

            if (!model.Ouders.Any())
            {
                TempData["Error"] = "Er is geen ouderaccount gekoppeld aan je profiel.";
                return RedirectToAction(nameof(Profiel));
            }

            return View(model);
        }

        [Authorize(Roles = "Zwemmer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OntkoppelOuder(OntkoppelOuderViewModel model)
        {
            var zwemmer = await userManager.GetUserAsync(User);

            if (zwemmer is null || await userManager.IsInRoleAsync(zwemmer, "Kind"))
                return Forbid();

            // Haal alle ouderkoppelingen van deze zwemmer op.
            var koppelingen = (await unitOfWork.VoogdZwemmers.GetAllAsync())
                .Where(vz => vz.ZwemmerId == zwemmer.Id)
                .ToList();

            if (!koppelingen.Any())
            {
                TempData["Error"] = "Er is geen ouderaccount gekoppeld aan je profiel.";
                return RedirectToAction(nameof(Profiel));
            }
            // Controleer of het model geldig is.
            if (!ModelState.IsValid)
            {
                await VulGekoppeldeOudersAsync(model, zwemmer.Id);
                return View(model);
            }


            // Controleer of de geselecteerde ouder effectief gekoppeld is.
            var geselecteerdeKoppeling = koppelingen
                .FirstOrDefault(vz => vz.VoogdId == model.OuderId);

            if (geselecteerdeKoppeling is null)
            {
                return Forbid();
            }

            

            var heeftWachtwoordIngevuld =
                !string.IsNullOrWhiteSpace(model.NieuwWachtwoord) ||
                !string.IsNullOrWhiteSpace(model.BevestigWachtwoord);

            if (heeftWachtwoordIngevuld)
            {
                if (string.IsNullOrWhiteSpace(model.NieuwWachtwoord))
                {
                    ModelState.AddModelError(
                        nameof(model.NieuwWachtwoord),
                        "Vul een nieuw wachtwoord in.");

                    await VulGekoppeldeOudersAsync(model, zwemmer.Id);
                    return View(model);
                }

                if (string.IsNullOrWhiteSpace(model.BevestigWachtwoord))
                {
                    ModelState.AddModelError(
                        nameof(model.BevestigWachtwoord),
                        "Bevestig je nieuwe wachtwoord.");

                    await VulGekoppeldeOudersAsync(model, zwemmer.Id);
                    return View(model);
                }

                // Genereer een wachtwoordreset-token.
                var token = await userManager.GeneratePasswordResetTokenAsync(zwemmer);

                // Stel het nieuwe wachtwoord in.
                var passwordResult = await userManager.ResetPasswordAsync(
                    zwemmer,
                    token,
                    model.NieuwWachtwoord);

                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                    {
                        ModelState.AddModelError(
                            nameof(model.NieuwWachtwoord),
                            error.Description);
                    }

                    await VulGekoppeldeOudersAsync(model, zwemmer.Id);
                    return View(model);
                }
            }

            // Verwijder uitsluitend de geselecteerde ouderkoppeling.
            unitOfWork.VoogdZwemmers.Delete(geselecteerdeKoppeling);

            await unitOfWork.SaveChangesAsync();

            // Zet de zwemmer indien nodig om naar de juiste rol.
            await ZetOmNaarZwemmerIndienZestienPlusAsync(zwemmer);

            var geselecteerdeOuder = await userManager.FindByIdAsync(model.OuderId);
            var ouderNaam = geselecteerdeOuder is null
                ? "de geselecteerde ouder"
                : $"{geselecteerdeOuder.Voornaam} {geselecteerdeOuder.Naam}".Trim();

            TempData["Success"] = heeftWachtwoordIngevuld
                ? $"De koppeling met {ouderNaam} is verwijderd en je eigen wachtwoord is ingesteld. Je unieke nummer ({zwemmer.UniekNummer}) blijft behouden."
                : $"De koppeling met {ouderNaam} is verwijderd. Je unieke nummer ({zwemmer.UniekNummer}) blijft behouden.";

            return RedirectToAction(nameof(Profiel));
        }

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

        private async Task ZetOmNaarZwemmerIndienZestienPlusAsync(CustomUser gebruiker)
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

        [HttpGet]
        public async Task<IActionResult> Forgot()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Forgot(
        WachtwoordVergetenViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);

            if (user is not null && user.IsActief && user.IsVerwijderd != true)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                var encodedToken = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(token)
                );

                var resetLink = Url.Action(
                    nameof(Reset),
                    "Account",
                    new
                    {
                        email = user.Email,
                        token = encodedToken
                    },
                    protocol: Request.Scheme
                );

                var vervangingen = new Dictionary<string, string>
                {
                    { "Naam", user.Voornaam ?? "gebruiker" },
                    { "WachtwoordResetLink", resetLink }
                };

                try
                {
                    await emailService.SendTemplateEmailAsync(
                        "WWReset",
                        user.Email!,
                        vervangingen);

                    TempData["Succes"] = "De e-mail werd succesvol verzonden.";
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
                "Als dit e-mailadres bij een account hoort, ontvang je een e-mail met een link om je wachtwoord opnieuw in te stellen.";

            return RedirectToAction(nameof(BevestigingForgot));
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult BevestigingForgot()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Reset(string email, string token)
        {
            try
            {
                var decodedToken = Encoding.UTF8.GetString(
                    WebEncoders.Base64UrlDecode(token));

                var user = await userManager.FindByEmailAsync(email);

                if (user is null ||
                    !await userManager.VerifyUserTokenAsync(
                        user,
                        userManager.Options.Tokens.PasswordResetTokenProvider,
                        UserManager<CustomUser>.ResetPasswordTokenPurpose,
                        decodedToken))
                {
                    return View("ResetLinkOngeldig");
                }

                var model = new WachtwoordResettenViewModel
                {
                    Email = email,
                    Token = decodedToken
                };

                ModelState.Remove(nameof(model.Token));

                return View(model);
            }
            catch (FormatException)
            {
                return View("ResetLinkOngeldig");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset(
        WachtwoordResettenViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                ModelState.AddModelError("",
                    "De resetlink is ongeldig of verlopen.");

                return View(model);
            }

            var result = await userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NieuwWachtwoord
            );

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        nameof(model.NieuwWachtwoord),
                        error.Description
                    );
                }

                return View(model);
            }

            TempData["Success"] = "Je wachtwoord werd succesvol gewijzigd.";

            return RedirectToAction(nameof(Login));
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> BevestigVerwijdering(string id)
        {
            var huidigeGebruikerId = userManager.GetUserId(User);

            if (id == huidigeGebruikerId)
            {
                TempData["Error"] =
                    "Je kunt je eigen account niet verwijderen.";

                return RedirectToAction(nameof(Views_Gebruiker_GebruikersBeheer));
            }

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

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerwijderGebruiker(
        BevestigVerwijderingViewModel model)
        {
            var huidigeGebruikerId = userManager.GetUserId(User);

            if (model.GebruikerId == huidigeGebruikerId)
            {
                TempData["Error"] =
                    "Je kunt je eigen account niet verwijderen.";

                return RedirectToAction(nameof(Views_Gebruiker_GebruikersBeheer));
            }

            var gebruiker = await userManager.FindByIdAsync(model.GebruikerId);

            if (gebruiker == null)
                return NotFound();

            var resultaat = await gebruikerVerwijderService
                .VerwijderGebruikerAsync(gebruiker);

            if (!resultaat.Succeeded)
            {
                TempData["Error"] =
                    "Er ging iets mis bij het verwijderen van de gebruiker.";

                return RedirectToAction(nameof(Views_Gebruiker_GebruikersBeheer));
            }

            TempData["Success"] =
                "De gebruiker werd succesvol verwijderd.";

            return RedirectToAction(nameof(Views_Gebruiker_GebruikersBeheer));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult WachtwoordInstellen(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest("Ongeldige link voor het instellen van een wachtwoord.");

            var model = new WachtwoordInstellenViewModel
            {
                UserId = userId,
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WachtwoordInstellen(WachtwoordInstellenViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByIdAsync(model.UserId);
            if (user is null)
            {
                TempData["Error"] = "Gebruiker niet gevonden.";
                return RedirectToAction(nameof(Login));
            }

            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NieuwWachtwoord);
            if (result.Succeeded)
            {
                TempData["Success"] = "Je wachtwoord is ingesteld! Je kunt nu inloggen met je e-mailadres.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult TijdelijkeProfielFoto()
        {
            var model = HttpContext.Session
                .GetJson<RegistratieViewModel>(SessieSleutel);

            if (model?.ProfielFotoPad is null ||
                !System.IO.File.Exists(model.ProfielFotoPad))
            {
                return NotFound();
            }

            var extensie = Path.GetExtension(model.ProfielFotoPad)
                .ToLowerInvariant();

            var contentType = extensie switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };

            if (contentType is null)
                return NotFound();

            return PhysicalFile(model.ProfielFotoPad, contentType);
        }

        private async Task VulGekoppeldeOudersAsync(
    OntkoppelOuderViewModel model,
    string zwemmerId)
        {
            var koppelingen = (await unitOfWork.VoogdZwemmers.GetAllAsync())
                .Where(vz => vz.ZwemmerId == zwemmerId)
                .ToList();

            model.Ouders.Clear();

            foreach (var koppeling in koppelingen)
            {
                var ouder = await userManager.FindByIdAsync(koppeling.VoogdId);

                if (ouder is null)
                    continue;

                model.Ouders.Add(new GekoppeldeOuderItemViewModel
                {
                    Id = ouder.Id,
                    VolledigeNaam = $"{ouder.Voornaam} {ouder.Naam}".Trim(),
                    Email = ouder.Email
                });
            }
        }
    }
}