namespace Zwemclub.Data
{
    public static class TestAccountSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<CustomUser>>();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            // Enkel gebruiken voor lokale testaccounts.
            const string testWachtwoord = "ZwemclubTest!2026";

            var testAccounts = new[]
            {
                (Gebruikersnaam: "zwemclub-ouder-5", Rol: "Ouder"),
                (Gebruikersnaam: "zwemclub-ouder-6", Rol: "Ouder"),
                (Gebruikersnaam: "zwemclub-ouder-7", Rol: "Ouder"),
                (Gebruikersnaam: "zwemclub-zwemmer-12", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-13", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-14", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-15", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-16", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-17", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-18", Rol: "Kind"),
                (Gebruikersnaam: "zwemclub-zwemmer-19", Rol: "Zwemmer"),
                (Gebruikersnaam: "zwemclub-trainer", Rol: "Trainer"),
                (Gebruikersnaam: "zwemclub-trainer-2", Rol: "Trainer"),
                (Gebruikersnaam: "zwemclub-trainer-4", Rol: "Trainer"),
                (Gebruikersnaam: "zwemclub-trainer-5", Rol: "Trainer"),
                (Gebruikersnaam: "zwemclub-zwemmer-7", Rol: "Zwemmer"),
                (Gebruikersnaam: "zwemclub-zwemmer-8", Rol: "Zwemmer"),
                (Gebruikersnaam: "zwemclub-zwemmer-9", Rol: "Zwemmer"),
                (Gebruikersnaam: "zwemclub-zwemmer-10", Rol: "Zwemmer"),
                (Gebruikersnaam: "zwemclub-zwemmer-11", Rol: "Zwemmer")
            };

            foreach (var account in testAccounts)
            {
                // Controleer of de rol bestaat.
                if (await roleManager.FindByNameAsync(account.Rol) == null)
                {
                    var rolResult = await roleManager.CreateAsync(
                        new IdentityRole(account.Rol));

                    if (!rolResult.Succeeded)
                    {
                        throw new Exception(
                            string.Join(", ", rolResult.Errors.Select(e => e.Description)));
                    }
                }

                // Zoek de gebruiker die via HasData() werd aangemaakt.
                var gebruiker = await userManager.FindByIdAsync(
    account.Gebruikersnaam);

                if (gebruiker == null)
                {
                    throw new Exception(
                        $"Testgebruiker {account.Gebruikersnaam} werd niet gevonden. " +
                        "Controleer of de migratie werd uitgevoerd.");
                }

                // Voeg alleen een wachtwoord toe als er nog geen is.
                if (string.IsNullOrEmpty(gebruiker.PasswordHash))
                {
                    var passwordResult = await userManager.AddPasswordAsync(
                        gebruiker, testWachtwoord);

                    if (!passwordResult.Succeeded)
                    {
                        throw new Exception(
                            $"Wachtwoord instellen voor {account.Gebruikersnaam} mislukt: " +
                            string.Join(", ", passwordResult.Errors.Select(e => e.Description)));
                    }
                }

                // Testaccounts mogen meteen inloggen.
                if (!gebruiker.EmailConfirmed)
                {
                    gebruiker.EmailConfirmed = true;

                    var updateResult = await userManager.UpdateAsync(gebruiker);

                    if (!updateResult.Succeeded)
                    {
                        throw new Exception(
                            string.Join(", ", updateResult.Errors.Select(e => e.Description)));
                    }
                }

                // Controleer of de gebruiker de juiste rol heeft.
                if (!await userManager.IsInRoleAsync(gebruiker, account.Rol))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        gebruiker, account.Rol);

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}
