using Zwemclub.Services;
using Zwemclub.Services.ActieveTrainerContext;
using Zwemclub.Services.EmailQueueService;
using Zwemclub.Services.EmailService;
using Zwemclub.Services.GebruikerVerwijderService;
using Zwemclub.Services.KindLeeftijdMeldingService;
using Zwemclub.Services.RegistratieService;
using Zwemclub.Services.TrainerGroepService;
using Zwemclub.Services.TrainerMeldingService;
using Zwemclub.Services.WedstrijdInschrijvingService;
using Zwemclub.Services.WedstrijdResultaatService;
using Zwemclub.Services.WedstrijdService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddDbContext<ZwemclubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LocalDBConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:LocalDBConnection ontbreekt.")));



builder.Services.AddIdentity<CustomUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = false;
})
    .AddEntityFrameworkStores<ZwemclubContext>()
    .AddDefaultTokenProviders();


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRegistratieService, RegistratieService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IWedstrijdInschrijvingService, WedstrijdInschrijvingService>();
builder.Services.AddScoped<IGebruikerVerwijderService,GebruikerVerwijderService>();
builder.Services.AddScoped<ITrainerGroepService, TrainerGroepService>();
builder.Services.AddScoped<IWedstrijdResultaatService, WedstrijdResultaatService>();
builder.Services.AddScoped<IWedstrijdService, WedstrijdService>();
builder.Services.AddScoped<ITrainerMeldingService, TrainerMeldingService>();
builder.Services.AddScoped<IEmailQueueService, EmailQueueService>();
builder.Services.AddHostedService<EmailQueueBackgroundService>();
builder.Services.AddScoped<ITrainerMeldingService, TrainerMeldingService>();
builder.Services.AddHostedService<VrijdagTrainerMeldingBackgroundService>();
builder.Services.AddScoped<IKindLeeftijdMeldingService,KindLeeftijdMeldingService>();
builder.Services.AddHostedService<KindLeeftijdWorker>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IActieveTrainerContext,ActieveTrainerContext>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Home/ToegangGeweigerd";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] rollen = ["Kind", "Zwemmer", "Ouder", "Trainer", "Voorzitter"];

    foreach (var rol in rollen)
    {
        if (!await roleManager.RoleExistsAsync(rol))
        {
            await roleManager.CreateAsync(new IdentityRole(rol));
        }
    }
}
await TestAccountSeeder.SeedAsync(app.Services);
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<CustomUser>>();
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var user = await userManager.FindByEmailAsync("voorzitter@zwemclub.example");

    if (user != null && !await userManager.HasPasswordAsync(user))
    {
        await userManager.AddPasswordAsync(user, "Voorzitter123!");
    }

    const string ouderRol = "Ouder";
    const string testOuderEmail = "test.ouder@zwemclub.local";
    const string testOuderWachtwoord = "TestOuder123!";

    if (!await roleManager.RoleExistsAsync(ouderRol))
    {
        await roleManager.CreateAsync(new IdentityRole(ouderRol));
    }

    var testOuder = await userManager.FindByEmailAsync(testOuderEmail);
    if (testOuder is null)
    {
        testOuder = new CustomUser
        {
            UserName = testOuderEmail,
            Email = testOuderEmail,
            EmailConfirmed = true,
            Voornaam = "Test",
            Naam = "Ouder",
            UniekNummer = "ZC-9901",
            IsActief = true,
            IsVerwijderd = false
        };

        var createResult = await userManager.CreateAsync(testOuder, testOuderWachtwoord);
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(testOuder, ouderRol);
        }
    }
    else if (!await userManager.IsInRoleAsync(testOuder, ouderRol))
    {
        await userManager.AddToRoleAsync(testOuder, ouderRol);
    }


    var dbContext = scope.ServiceProvider
        .GetRequiredService<ZwemclubContext>();

    // Ensure the required roles exist.
    foreach (var roleName in new[] { "Kind", "Ouder" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(roleName));

            if (!result.Succeeded)
                throw new Exception(
                    $"Kon de rol {roleName} niet aanmaken: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    // Create or retrieve a development test user.
    async Task<CustomUser> EnsureTestUserAsync(
        string email,
        string password,
        string voornaam,
        string naam,
        string uniekNummer,
        DateOnly? geboortedatum,
        string rol)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new CustomUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,

                Voornaam = voornaam,
                Naam = naam,
                UniekNummer = uniekNummer,
                Geboortedatum = geboortedatum,

                IsActief = true,
                IsVerwijderd = false
            };

            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                throw new Exception(
                    $"Kon testgebruiker {email} niet aanmaken: " +
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }
        }
        else
        {
            // Make sure the existing test user remains eligible.
            user.Voornaam = voornaam;
            user.Naam = naam;
            user.UniekNummer = uniekNummer;
            user.Geboortedatum = geboortedatum;
            user.IsActief = true;
            user.IsVerwijderd = false;

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                throw new Exception(
                    $"Kon testgebruiker {email} niet bijwerken: " +
                    string.Join(", ", updateResult.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, rol))
        {
            var roleResult = await userManager.AddToRoleAsync(user, rol);

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    $"Kon rol {rol} niet toewijzen aan {email}: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        return user;
    }

    // TEST GUARDIAN
    // Replace this address with an inbox you can actually access!
    var ouder = await EnsureTestUserAsync(
        email: "oudertest@outlook.com",
        password: "Test123!",
        voornaam: "Test",
        naam: "Ouder",
        uniekNummer: "TEST-OUDER-16",
        geboortedatum: new DateOnly(1980, 1, 1),
        rol: "Ouder");

    // TEST CHILD (16 years old)
    var kind = await EnsureTestUserAsync(
        email: "test-kind-16@kind.zwemclub.local",
        password: "Test!Kind16-2026",
        voornaam: "Test",
        naam: "Zestienjaar",
        uniekNummer: "TEST-16-001",
        geboortedatum: new DateOnly(2010, 1, 1),
        rol: "Kind");
   
    var bestaandeTestMeldingen = await dbContext.KindLeeftijdMeldingen
    .Where(m =>
        m.KindUserId == kind.Id &&
        m.MijlpaalLeeftijd == 16)
    .ToListAsync();

    if (bestaandeTestMeldingen.Any())
    {
        dbContext.KindLeeftijdMeldingen.RemoveRange(bestaandeTestMeldingen);

        await dbContext.SaveChangesAsync();

        app.Logger.LogInformation(
            "16-jaarmeldingen voor het development-testaccount zijn gereset.");
    }

    // Link guardian and child if the relationship does not exist yet.
    var bestaatKoppeling = await dbContext.Set<VoogdZwemmer>()
        .AnyAsync(v =>
            v.VoogdId == ouder.Id &&
            v.ZwemmerId == kind.Id);

    if (!bestaatKoppeling)
    {
        dbContext.Set<VoogdZwemmer>().Add(new VoogdZwemmer
        {
            VoogdId = ouder.Id,
            ZwemmerId = kind.Id
        });

        await dbContext.SaveChangesAsync();
    }
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
