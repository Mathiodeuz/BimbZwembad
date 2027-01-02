using Zwemclub.Data.Development;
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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    await DevelopmentDataSeeder.SeedAsync(app.Services);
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
