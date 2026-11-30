namespace Zwemclub.Services.GebruikerVerwijderService
{
    public class GebruikerVerwijderService(UserManager<CustomUser> userManager
        , IWebHostEnvironment environment) : IGebruikerVerwijderService
    {
        public async Task<IdentityResult> VerwijderGebruikerAsync(CustomUser gebruiker)
        {
            var oorspronkelijkeRollen =
                await userManager.GetRolesAsync(gebruiker);

            // Bewaar het pad van de profielfoto.
            var profielFoto = gebruiker.ProfielFoto;

            // Verwijder eerst de bestaande rollen.
            var roleResult = await userManager.RemoveFromRolesAsync(
                gebruiker, oorspronkelijkeRollen);

            if (!roleResult.Succeeded)
                return roleResult;

            // Account anonimiseren.
            gebruiker.Voornaam = "<<Verwijderd>>";
            gebruiker.Naam = "<<Verwijderd>>";
            gebruiker.Email = $"deleted_{gebruiker.Id}@deleted.local";
            gebruiker.UserName = $"deleted_{gebruiker.Id}";
            gebruiker.UniekNummer = $"<<Verwijderd>>_{gebruiker.Id}";

            gebruiker.PhoneNumber = null;
            gebruiker.Geboortedatum = null;
            gebruiker.GeslachtId = null;
            gebruiker.FederatieNummer = null;
            gebruiker.ProfielFoto = null;

            gebruiker.IsActief = false;
            gebruiker.IsVerwijderd = true;

            var updateResult = await userManager.UpdateAsync(gebruiker);

            if (!updateResult.Succeeded)
            {
                // Herstel de oorspronkelijke rollen.
                await userManager.AddToRolesAsync(
                    gebruiker, oorspronkelijkeRollen);

                return updateResult;
            }

            // Database-update is geslaagd: verwijder nu de profielfoto.
            if (!string.IsNullOrEmpty(profielFoto))
            {
                var fotoPad = Path.Combine(
                    environment.WebRootPath,
                    profielFoto.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(fotoPad))
                    File.Delete(fotoPad);
            }

            return IdentityResult.Success;
        }
    }
}
