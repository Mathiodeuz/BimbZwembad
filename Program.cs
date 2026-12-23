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
