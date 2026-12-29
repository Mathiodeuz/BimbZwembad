using Zwemclub.ViewModels.AccountViewModels;

namespace Zwemclub.Services.RegistratieService
{
    public class RegistratieService(UserManager<CustomUser> userManager,
        IUnitOfWork unitOfWork,
        IWebHostEnvironment environment) : IRegistratieService
    {
        public async Task<IdentityResult> RegistreerAsync(RegistratieViewModel model)
        {
            if (model.Rol is not ("Zwemmer" or "Ouder" or "Kind"))
                return IdentityResult.Failed(new IdentityError { Description = "Ongeldige rol." });

            if (!model.CanUsePicture.HasValue)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "MissingPicturePermission",
                    Description = "Maak een keuze over het gebruik van je foto's."
                });
            }
            var nummer = await unitOfWork.Gebruikers.GetVolgendeUniekNummerAsync();
            var uniekNummer = $"ZC-{nummer:D4}";

            var geslachten = await unitOfWork.Geslachten.GetAllAsync();

            var geslachtBestaat = geslachten.Any(g =>
                g.Id == model.GeslachtId && !g.IsVerwijderd);

            if (!geslachtBestaat)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidGender",
                    Description = "Ongeldig geslacht geselecteerd."
                });
            }

            var heeftEmail = !string.IsNullOrWhiteSpace(model.Email);
            var email = heeftEmail ? model.Email!.Trim() : null;
            var userName = heeftEmail ? email! : uniekNummer;

            var user = new CustomUser
            {
                UserName = userName,
                Email = email,
                PhoneNumber = string.IsNullOrWhiteSpace(model.Telefoon) ? null : model.Telefoon.Trim(),
                Voornaam = model.Voornaam,
                Naam = model.Naam,
                ProfielFoto = model.ProfielFotoPad,
                Geboortedatum = model.Geboortedatum,
                GeslachtId = model.GeslachtId!.Value,
                UniekNummer = uniekNummer,
                CanUsePictures = model.CanUsePicture == true,
                IsActief = true,
                IsVerwijderd = false
            };

            if (!string.IsNullOrEmpty(model.ProfielFotoPad)
                && File.Exists(model.ProfielFotoPad))
            {
                var uploadMap = Path.Combine(
                    environment.WebRootPath,
                    "uploads",
                    "profiel");

                Directory.CreateDirectory(uploadMap);

                var extensie = Path.GetExtension(model.ProfielFotoPad);
                var bestandsnaam = $"{Guid.NewGuid()}{extensie}";

                var definitiefPad = Path.Combine(uploadMap, bestandsnaam);

                File.Move(model.ProfielFotoPad, definitiefPad);

                user.ProfielFoto = $"/uploads/profiel/{bestandsnaam}";
            }

            var result = await userManager.CreateAsync(user, model.Wachtwoord);
            if (!result.Succeeded)
                return result;

            var rolResult = await userManager.AddToRoleAsync(user, model.Rol);
            if (!rolResult.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return rolResult;
            }

            return IdentityResult.Success;
        }
    }
}

