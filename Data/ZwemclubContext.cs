namespace Zwemclub.Data
{
    public class ZwemclubContext(DbContextOptions<ZwemclubContext> options) : IdentityDbContext<CustomUser>(options)
    {
        
        public DbSet<Parameter> Parameters => Set<Parameter>();
        public DbSet<TrainerGroep> TrainerGroepen => Set<TrainerGroep>();
        public DbSet<ReeksType> ReeksTypes => Set<ReeksType>();
        public DbSet<InschrijvingWedstrijd> InschrijvingWedstrijden => Set<InschrijvingWedstrijd>();
        public DbSet<WedstrijdReeks> WedstrijdReeksen => Set<WedstrijdReeks>();
        public DbSet<KindLeeftijdMelding> KindLeeftijdMeldingen => Set<KindLeeftijdMelding>();


        public DbSet<EmailQueue> EmailQueue => Set<EmailQueue>();
        public DbSet<Mail> Mails => Set<Mail>();
        public DbSet<VoogdZwemmer> VoogdZwemmers => Set<VoogdZwemmer>();
        public DbSet<Plaats> Plaatsen => Set<Plaats>();
        public DbSet<Geslacht> Geslachten => Set<Geslacht>();
        public DbSet<Wedstrijd> Wedstrijden => Set<Wedstrijd>();
        public DbSet<ContactBericht> ContactBerichten => Set<ContactBericht>();
        public DbSet<VerzondenMail> VerzondenMails => Set<VerzondenMail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CustomUser>().ToTable("AspNetUsers");
            modelBuilder.Entity<Parameter>().ToTable("Parameter");
            modelBuilder.Entity<TrainerGroep>().ToTable("TrainerGroep");
            modelBuilder.Entity<ReeksType>().ToTable("ReeksType");
            modelBuilder.Entity<WedstrijdReeks>().HasData(
                new WedstrijdReeks
                {
                    Id = 2,
                    GeslachtId = 2,
                    ReeksTypeId = 1,
                    WedstrijdId = 1,
                    Startuur = "10:15",
                    MaxAantalInschrijvingen = 24
                },
                new WedstrijdReeks
                {
                    Id = 3,
                    GeslachtId = 3,
                    ReeksTypeId = 1,
                    WedstrijdId = 1,
                    Startuur = "10:30",
                    MaxAantalInschrijvingen = 24
                },
                new WedstrijdReeks
                {
                    Id = 4,
                    GeslachtId = 1,
                    ReeksTypeId = 2,
                    WedstrijdId = 1,
                    Startuur = "11:00",
                    MaxAantalInschrijvingen = 24
                },
                new WedstrijdReeks
                {
                    Id = 5,
                    GeslachtId = 2,
                    ReeksTypeId = 2,
                    WedstrijdId = 1,
                    Startuur = "11:15",
                    MaxAantalInschrijvingen = 24
                },
                new WedstrijdReeks
                {
                    Id = 6,
                    GeslachtId = 3,
                    ReeksTypeId = 2,
                    WedstrijdId = 1,
                    Startuur = "11:30",
                    MaxAantalInschrijvingen = 24
                });
            modelBuilder.Entity<WedstrijdReeks>().HasData(
    new WedstrijdReeks
    {
        Id = 7,
        GeslachtId = 1,
        ReeksTypeId = 1,
        WedstrijdId = 2,
        Startuur = "10:00",
        MaxAantalInschrijvingen = 12,
        IsVerwijderd = false
    },
    new WedstrijdReeks
    {
        Id = 8,
        GeslachtId = 2,
        ReeksTypeId = 1,
        WedstrijdId = 2,
        Startuur = "10:30",
        MaxAantalInschrijvingen = 12,
        IsVerwijderd = false
    },
    new WedstrijdReeks
    {
        Id = 9,
        GeslachtId = 3,
        ReeksTypeId = 2,
        WedstrijdId = 2,
        Startuur = "11:00",
        MaxAantalInschrijvingen = 12,
        IsVerwijderd = false
    },
    new WedstrijdReeks
    {
        Id = 10,
        GeslachtId = 1,
        ReeksTypeId = 2,
        WedstrijdId = 2,
        Startuur = "11:00",
        MaxAantalInschrijvingen = 16,
        IsVerwijderd = false
    }
);

            modelBuilder.Entity<InschrijvingWedstrijd>().ToTable("InschrijvingWedstrijd");
            modelBuilder.Entity<WedstrijdReeks>().ToTable("WedstrijdReeks");
            modelBuilder.Entity<EmailQueue>().ToTable("EmailQueue");

            
            modelBuilder.Entity<Mail>().ToTable("Mail");
            modelBuilder.Entity<VoogdZwemmer>().ToTable("VoogdZwemmer");
            modelBuilder.Entity<Plaats>().ToTable("Plaats");
            modelBuilder.Entity<Geslacht>().ToTable("Geslacht");
            modelBuilder.Entity<Wedstrijd>().ToTable("Wedstrijd");
            modelBuilder.Entity<VerzondenMail>().ToTable("VerzondenMail");

            modelBuilder.Entity<CustomUser>()
                .HasOne(e => e.Geslacht)
                .WithMany(e => e.Gebruikers)
                .HasForeignKey(e => e.GeslachtId)
                .OnDelete(DeleteBehavior.SetNull);

            

            modelBuilder.Entity<VoogdZwemmer>()
                .HasOne(e => e.Voogd)
                .WithMany(e => e.ZwemmersAlsVoogd)
                .HasForeignKey(e => e.VoogdId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<VoogdZwemmer>()
                .HasOne(e => e.Zwemmer)
                .WithMany(e => e.VoogdenAlsZwemmer)
                .HasForeignKey(e => e.ZwemmerId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<TrainerGroep>()
                .HasOne(e => e.Trainer)
                .WithMany(e => e.ZwemmersAlsTrainer)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<TrainerGroep>()
                .HasOne(e => e.Zwemmer)
                .WithMany(e => e.TrainersAlsZwemmer)
                .HasForeignKey(e => e.ZwemmerId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<InschrijvingWedstrijd>()
                .HasOne(e => e.Zwemmer)
                .WithMany(e => e.WedstrijdInschrijvingen)
                .HasForeignKey(e => e.ZwemmerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InschrijvingWedstrijd>()
                .HasOne(e => e.WedstrijdReeks)
                .WithMany(e => e.Inschrijvingen)
                .HasForeignKey(e => e.WedstrijdReeksId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WedstrijdReeks>()
                .HasOne(e => e.Geslacht)
                .WithMany(e => e.WedstrijdReeksen)
                .HasForeignKey(e => e.GeslachtId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WedstrijdReeks>()
                .HasOne(e => e.ReeksType)
                .WithMany(e => e.WedstrijdReeksen)
                .HasForeignKey(e => e.ReeksTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WedstrijdReeks>()
                .HasOne(e => e.Wedstrijd)
                .WithMany(e => e.Reeksen)
                .HasForeignKey(e => e.WedstrijdId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Wedstrijd>()
                .HasOne(e => e.Plaats)
                .WithMany(e => e.Wedstrijden)
                .HasForeignKey(e => e.PlaatsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomUser>().HasIndex(e => e.UniekNummer).IsUnique();
        
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "rol-voorzitter", Name = "Voorzitter", NormalizedName = "VOORZITTER", ConcurrencyStamp = "rol-voorzitter-v1" },
                new IdentityRole { Id = "rol-trainer", Name = "Trainer", NormalizedName = "TRAINER", ConcurrencyStamp = "rol-trainer-v1" },
                new IdentityRole { Id = "rol-ouder", Name = "Ouder", NormalizedName = "OUDER", ConcurrencyStamp = "rol-ouder-v1" },
                new IdentityRole { Id = "rol-kind", Name = "Kind", NormalizedName = "KIND", ConcurrencyStamp = "rol-kind-v1" },
                new IdentityRole { Id = "rol-zwemmer", Name = "Zwemmer", NormalizedName = "ZWEMMER", ConcurrencyStamp = "rol-zwemmer-v1" });

            modelBuilder.Entity<Geslacht>().HasData(
                new Geslacht { Id = 1, Naam = "Man" },
                new Geslacht { Id = 2, Naam = "Vrouw" },
                new Geslacht { Id = 3, Naam = "Andere" });

            // Vaste stamps voorkomen modelwijzigingen bij iedere nieuwe migratie.
            // Deze voorbeeldprofielen hebben bewust geen wachtwoord of werkende login.
            modelBuilder.Entity<CustomUser>().HasData(
                new CustomUser
                {
                    Id = "zwemclub-ouder",
                    UserName = "ouder@zwemclub.example",
                    NormalizedUserName = "OUDER@ZWEMCLUB.EXAMPLE",
                    Email = "ouder@zwemclub.example",
                    NormalizedEmail = "OUDER@ZWEMCLUB.EXAMPLE",
                    Naam = "Peeters",
                    Voornaam = "Sofie",
                    Geboortedatum = new DateOnly(1985, 3, 12),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0001",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "ouder-security-v1",
                    ConcurrencyStamp = "ouder-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer",
                    UserName = "zwemmer@zwemclub.example",
                    NormalizedUserName = "ZWEMMER@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer@zwemclub.example",
                    NormalizedEmail = "ZWEMMER@ZWEMCLUB.EXAMPLE",
                    Naam = "Peeters",
                    Voornaam = "Noah",
                    Geboortedatum = new DateOnly(2012, 6, 20),
                    GeslachtId = 1,
                    UniekNummer = "ZC-0002",
                    FederatieNummer = "VZF-0002",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-security-v1",
                    ConcurrencyStamp = "zwemmer-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-trainer",
                    UserName = "trainer@zwemclub.example",
                    NormalizedUserName = "TRAINER@ZWEMCLUB.EXAMPLE",
                    Email = "trainer@zwemclub.example",
                    NormalizedEmail = "TRAINER@ZWEMCLUB.EXAMPLE",
                    Naam = "Janssens",
                    Voornaam = "Bram",
                    GeslachtId = 1,
                    UniekNummer = "ZC-0003",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "trainer-security-v1",
                    ConcurrencyStamp = "trainer-concurrency-v1"
                });

            modelBuilder.Entity<CustomUser>().HasData(
                new CustomUser
                {
                    Id = "zwemclub-voorzitter",
                    UserName = "voorzitter@zwemclub.example",
                    NormalizedUserName = "VOORZITTER@ZWEMCLUB.EXAMPLE",
                    Email = "voorzitter@zwemclub.example",
                    NormalizedEmail = "VOORZITTER@ZWEMCLUB.EXAMPLE",
                    Naam = "Vermeulen",
                    Voornaam = "An",
                    GeslachtId = 2,
                    UniekNummer = "ZC-0004",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "voorzitter-security-v1",
                    ConcurrencyStamp = "voorzitter-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer-2",
                    UserName = "zwemmer-2@zwemclub.example",
                    NormalizedUserName = "ZWEMMER-2@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer-2@zwemclub.example",
                    NormalizedEmail = "ZWEMMER-2@ZWEMCLUB.EXAMPLE",
                    Naam = "De Smet",
                    Voornaam = "Lars",
                    Geboortedatum = new DateOnly(2011, 2, 14),
                    GeslachtId = 1,
                    UniekNummer = "ZC-0005",
                    FederatieNummer = "VZF-0005",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-2-security-v1",
                    ConcurrencyStamp = "zwemmer-2-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer-3",
                    UserName = "zwemmer-3@zwemclub.example",
                    NormalizedUserName = "ZWEMMER-3@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer-3@zwemclub.example",
                    NormalizedEmail = "ZWEMMER-3@ZWEMCLUB.EXAMPLE",
                    Naam = "Willems",
                    Voornaam = "Emma",
                    Geboortedatum = new DateOnly(2012, 7, 9),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0006",
                    FederatieNummer = "VZF-0006",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-3-security-v1",
                    ConcurrencyStamp = "zwemmer-3-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer-4",
                    UserName = "zwemmer-4@zwemclub.example",
                    NormalizedUserName = "ZWEMMER-4@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer-4@zwemclub.example",
                    NormalizedEmail = "ZWEMMER-4@ZWEMCLUB.EXAMPLE",
                    Naam = "Maes",
                    Voornaam = "Alex",
                    Geboortedatum = new DateOnly(2011, 11, 3),
                    GeslachtId = 3,
                    UniekNummer = "ZC-0007",
                    FederatieNummer = "VZF-0007",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-4-security-v1",
                    ConcurrencyStamp = "zwemmer-4-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer-5",
                    UserName = "zwemmer-5@zwemclub.example",
                    NormalizedUserName = "ZWEMMER-5@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer-5@zwemclub.example",
                    NormalizedEmail = "ZWEMMER-5@ZWEMCLUB.EXAMPLE",
                    Naam = "Jacobs",
                    Voornaam = "Milan",
                    Geboortedatum = new DateOnly(2013, 1, 18),
                    GeslachtId = 1,
                    UniekNummer = "ZC-0008",
                    FederatieNummer = "VZF-0008",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-5-security-v1",
                    ConcurrencyStamp = "zwemmer-5-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-zwemmer-6",
                    UserName = "zwemmer-6@zwemclub.example",
                    NormalizedUserName = "ZWEMMER-6@ZWEMCLUB.EXAMPLE",
                    Email = "zwemmer-6@zwemclub.example",
                    NormalizedEmail = "ZWEMMER-6@ZWEMCLUB.EXAMPLE",
                    Naam = "Claes",
                    Voornaam = "Louise",
                    Geboortedatum = new DateOnly(2012, 9, 22),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0009",
                    FederatieNummer = "VZF-0009",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "zwemmer-6-security-v1",
                    ConcurrencyStamp = "zwemmer-6-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-ouder-2",
                    UserName = "ouder-2@zwemclub.example",
                    NormalizedUserName = "OUDER-2@ZWEMCLUB.EXAMPLE",
                    Email = "ouder-2@zwemclub.example",
                    NormalizedEmail = "OUDER-2@ZWEMCLUB.EXAMPLE",
                    Naam = "De Smet",
                    Voornaam = "Koen",
                    Geboortedatum = new DateOnly(1982, 5, 10),
                    GeslachtId = 1,
                    UniekNummer = "ZC-0010",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "ouder-2-security-v1",
                    ConcurrencyStamp = "ouder-2-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-ouder-3",
                    UserName = "ouder-3@zwemclub.example",
                    NormalizedUserName = "OUDER-3@ZWEMCLUB.EXAMPLE",
                    Email = "ouder-3@zwemclub.example",
                    NormalizedEmail = "OUDER-3@ZWEMCLUB.EXAMPLE",
                    Naam = "Willems",
                    Voornaam = "Sara",
                    Geboortedatum = new DateOnly(1984, 8, 16),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0011",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "ouder-3-security-v1",
                    ConcurrencyStamp = "ouder-3-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-ouder-4",
                    UserName = "ouder-4@zwemclub.example",
                    NormalizedUserName = "OUDER-4@ZWEMCLUB.EXAMPLE",
                    Email = "ouder-4@zwemclub.example",
                    NormalizedEmail = "OUDER-4@ZWEMCLUB.EXAMPLE",
                    Naam = "Maes",
                    Voornaam = "Robin",
                    Geboortedatum = new DateOnly(1983, 12, 7),
                    GeslachtId = 3,
                    UniekNummer = "ZC-0012",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "ouder-4-security-v1",
                    ConcurrencyStamp = "ouder-4-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-trainer-2",
                    UserName = "trainer-2@zwemclub.example",
                    NormalizedUserName = "TRAINER-2@ZWEMCLUB.EXAMPLE",
                    Email = "trainer-2@zwemclub.example",
                    NormalizedEmail = "TRAINER-2@ZWEMCLUB.EXAMPLE",
                    Naam = "Van den Broeck",
                    Voornaam = "Julie",
                    Geboortedatum = new DateOnly(1990, 3, 25),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0013",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "trainer-2-security-v1",
                    ConcurrencyStamp = "trainer-2-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-trainer-3",
                    UserName = "trainer-3@zwemclub.example",
                    NormalizedUserName = "TRAINER-3@ZWEMCLUB.EXAMPLE",
                    Email = "trainer-3@zwemclub.example",
                    NormalizedEmail = "TRAINER-3@ZWEMCLUB.EXAMPLE",
                    Naam = "Verstraeten",
                    Voornaam = "Tom",
                    Geboortedatum = new DateOnly(1988, 10, 12),
                    GeslachtId = 1,
                    UniekNummer = "ZC-0014",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "trainer-3-security-v1",
                    ConcurrencyStamp = "trainer-3-concurrency-v1"
                },
                new CustomUser
                {
                    Id = "zwemclub-trainer-4",
                    UserName = "trainer-4@zwemclub.example",
                    NormalizedUserName = "TRAINER-4@ZWEMCLUB.EXAMPLE",
                    Email = "trainer-4@zwemclub.example",
                    NormalizedEmail = "TRAINER-4@ZWEMCLUB.EXAMPLE",
                    Naam = "Peeters",
                    Voornaam = "Sarah",
                    Geboortedatum = new DateOnly(1992, 4, 12),
                    GeslachtId = 2,
                    UniekNummer = "ZC-0015",
                    IsActief = true,
                    IsVerwijderd = false,
                    SecurityStamp = "trainer-4-security-v1",
                    ConcurrencyStamp = "trainer-4-concurrency-v1"
                },
    new CustomUser
    {
        Id = "zwemclub-trainer-5",
        UserName = "trainer-5@zwemclub.example",
        NormalizedUserName = "TRAINER-5@ZWEMCLUB.EXAMPLE",
        Email = "trainer-5@zwemclub.example",
        NormalizedEmail = "TRAINER-5@ZWEMCLUB.EXAMPLE",
        Naam = "Dubois",
        Voornaam = "Thomas",
        Geboortedatum = new DateOnly(1987, 8, 21),
        GeslachtId = 1,
        UniekNummer = "ZC-0016",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "trainer-5-security-v1",
        ConcurrencyStamp = "trainer-5-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-7",
        UserName = "zwemmer-7@zwemclub.example",
        NormalizedUserName = "ZWEMMER-7@ZWEMCLUB.EXAMPLE",
        Email = "zwemmer-7@zwemclub.example",
        NormalizedEmail = "ZWEMMER-7@ZWEMCLUB.EXAMPLE",
        Naam = "Peeters",
        Voornaam = "Liam",
        Geboortedatum = new DateOnly(2013, 5, 14),
        GeslachtId = 1,
        UniekNummer = "ZC-0017",
        FederatieNummer = "VZF-0017",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-7-security-v1",
        ConcurrencyStamp = "zwemmer-7-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-8",
        UserName = "zwemmer-8@zwemclub.example",
        NormalizedUserName = "ZWEMMER-8@ZWEMCLUB.EXAMPLE",
        Email = "zwemmer-8@zwemclub.example",
        NormalizedEmail = "ZWEMMER-8@ZWEMCLUB.EXAMPLE",
        Naam = "Willems",
        Voornaam = "Noor",
        Geboortedatum = new DateOnly(2014, 1, 9),
        GeslachtId = 2,
        UniekNummer = "ZC-0018",
        FederatieNummer = "VZF-0018",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-8-security-v1",
        ConcurrencyStamp = "zwemmer-8-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-9",
        UserName = "zwemmer-9@zwemclub.example",
        NormalizedUserName = "ZWEMMER-9@ZWEMCLUB.EXAMPLE",
        Email = "zwemmer-9@zwemclub.example",
        NormalizedEmail = "ZWEMMER-9@ZWEMCLUB.EXAMPLE",
        Naam = "Jacobs",
        Voornaam = "Mats",
        Geboortedatum = new DateOnly(2012, 10, 3),
        GeslachtId = 1,
        UniekNummer = "ZC-0019",
        FederatieNummer = "VZF-0019",
        IsActief = false,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-9-security-v1",
        ConcurrencyStamp = "zwemmer-9-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-10",
        UserName = "zwemmer-10@zwemclub.example",
        NormalizedUserName = "ZWEMMER-10@ZWEMCLUB.EXAMPLE",
        Email = "zwemmer-10@zwemclub.example",
        NormalizedEmail = "ZWEMMER-10@ZWEMCLUB.EXAMPLE",
        Naam = "Maes",
        Voornaam = "Ella",
        Geboortedatum = new DateOnly(2013, 3, 17),
        GeslachtId = 2,
        UniekNummer = "ZC-0020",
        FederatieNummer = "VZF-0020",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-10-security-v1",
        ConcurrencyStamp = "zwemmer-10-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-11",
        UserName = "zwemmer-11@zwemclub.example",
        NormalizedUserName = "ZWEMMER-11@ZWEMCLUB.EXAMPLE",
        Email = "zwemmer-11@zwemclub.example",
        NormalizedEmail = "ZWEMMER-11@ZWEMCLUB.EXAMPLE",
        Naam = "Claes",
        Voornaam = "Finn",
        Geboortedatum = new DateOnly(2012, 12, 6),
        GeslachtId = 1,
        UniekNummer = "ZC-0021",
        FederatieNummer = "VZF-0021",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-11-security-v1",
        ConcurrencyStamp = "zwemmer-11-concurrency-v1"
    }
                );

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { UserId = "zwemclub-ouder", RoleId = "rol-ouder" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-trainer", RoleId = "rol-trainer" },
                new IdentityUserRole<string> { UserId = "zwemclub-voorzitter", RoleId = "rol-voorzitter" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-2", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-3", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-4", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-5", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-6", RoleId = "rol-zwemmer" },
                new IdentityUserRole<string> { UserId = "zwemclub-ouder-2", RoleId = "rol-ouder" },
                new IdentityUserRole<string> { UserId = "zwemclub-ouder-3", RoleId = "rol-ouder" },
                new IdentityUserRole<string> { UserId = "zwemclub-ouder-4", RoleId = "rol-ouder" },
                new IdentityUserRole<string> { UserId = "zwemclub-trainer-2", RoleId = "rol-trainer" },
                new IdentityUserRole<string> { UserId = "zwemclub-trainer-3", RoleId = "rol-trainer" });

            modelBuilder.Entity<Plaats>().HasData(new Plaats
            {
                Id = 1,
                Naam = "Sportoase Leuven",
                Straat = "Philipssite",
                HuisNummer = "6",
                Postcode = "3001",
                Gemeente = "Leuven",
                Land = "België"
            });

            modelBuilder.Entity<Wedstrijd>().HasData(new Wedstrijd
            {
                Id = 1,
                Naam = "Zwemclub herfstmeeting",
                Datum = new DateOnly(2026, 11, 15),
                DeadlineInschrijven = new DateTime(2026, 11, 8, 20, 0, 0),
                PlaatsId = 1
            });

            modelBuilder.Entity<Wedstrijd>().HasData(new Wedstrijd
            {
                Id = 2,
                Naam = "Zwemclub wintermeeting",
                Datum = new DateOnly(2027, 1, 17),
                DeadlineInschrijven = new DateTime(2027, 1, 10, 20, 0, 0),
                PlaatsId = 1,
                IsVerwijderd = false
            });

            modelBuilder.Entity<ReeksType>().HasData(
                new ReeksType { Id = 1, Naam = "50 meter vrije slag" },
                new ReeksType { Id = 2, Naam = "100 meter schoolslag" });

            modelBuilder.Entity<WedstrijdReeks>().HasData(new WedstrijdReeks
            {
                Id = 1,
                GeslachtId = 1,
                ReeksTypeId = 1,
                WedstrijdId = 1,
                Startuur = "10:00",
                MaxAantalInschrijvingen = 24
            });

            modelBuilder.Entity<InschrijvingWedstrijd>().HasData(new InschrijvingWedstrijd
            {
                Id = 1,
                ZwemmerId = "zwemclub-zwemmer",
                WedstrijdReeksId = 1,
                TrainerId = null,
                DatumInschrijving = new DateTime(2026, 10, 20, 18, 0, 0)
            });

            modelBuilder.Entity<InschrijvingWedstrijd>().HasData(
                new InschrijvingWedstrijd
                {
                    Id = 2,
                    ZwemmerId = "zwemclub-zwemmer",
                    WedstrijdReeksId = 4,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 3,
                    ZwemmerId = "zwemclub-zwemmer-2",
                    WedstrijdReeksId = 1,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 4,
                    ZwemmerId = "zwemclub-zwemmer-2",
                    WedstrijdReeksId = 4,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 5,
                    ZwemmerId = "zwemclub-zwemmer-3",
                    WedstrijdReeksId = 2,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 6,
                    ZwemmerId = "zwemclub-zwemmer-3",
                    WedstrijdReeksId = 5,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 7,
                    ZwemmerId = "zwemclub-zwemmer-4",
                    WedstrijdReeksId = 3,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 8,
                    ZwemmerId = "zwemclub-zwemmer-4",
                    WedstrijdReeksId = 6,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 9,
                    ZwemmerId = "zwemclub-zwemmer-5",
                    WedstrijdReeksId = 1,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 10,
                    ZwemmerId = "zwemclub-zwemmer-5",
                    WedstrijdReeksId = 4,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 11,
                    ZwemmerId = "zwemclub-zwemmer-6",
                    WedstrijdReeksId = 2,
                    TrainerId = null,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                },
                new InschrijvingWedstrijd
                {
                    Id = 12,
                    ZwemmerId = "zwemclub-zwemmer-6",
                    TrainerId = null,
                    WedstrijdReeksId = 5,
                    DatumInschrijving = new DateTime(2026, 10, 23, 18, 0, 0),
                    DatumDefinitief = new DateTime(2026, 10, 24, 12, 0, 0)
                });

            modelBuilder.Entity<InschrijvingWedstrijd>().HasData(
    // Provisional registration: can be definitively confirmed or cancelled.
    new InschrijvingWedstrijd
    {
        Id = 13,
        ZwemmerId = "zwemclub-zwemmer-2",
        WedstrijdReeksId = 7,
        TrainerId = "zwemclub-trainer-2",
        DatumInschrijving = new DateTime(2026, 12, 1, 10, 0, 0),
        DatumDefinitief = null,
        DatumAnnulatie = null,
        RedenAnnulatie = null,
        IsVerwijderd = false
    },

    // Definitive registration: should appear in the public competition overview.
    new InschrijvingWedstrijd
    {
        Id = 14,
        ZwemmerId = "zwemclub-zwemmer-3",
        WedstrijdReeksId = 8,
        TrainerId = "zwemclub-trainer-2",
        DatumInschrijving = new DateTime(2026, 12, 2, 11, 0, 0),
        DatumDefinitief = new DateTime(2026, 12, 2, 12, 0, 0),
        DatumAnnulatie = null,
        RedenAnnulatie = null,
        IsVerwijderd = false
    },

    // Cancelled registration: should be visible in the trainer's overview.
    new InschrijvingWedstrijd
    {
        Id = 15,
        ZwemmerId = "zwemclub-zwemmer-6",
        WedstrijdReeksId = 9,
        TrainerId = "zwemclub-trainer-2",
        DatumInschrijving = new DateTime(2026, 12, 3, 10, 0, 0),
        DatumDefinitief = null,
        DatumAnnulatie = new DateTime(2026, 12, 4, 10, 0, 0),
        RedenAnnulatie = "Kan wegens omstandigheden niet deelnemen.",
        IsVerwijderd = false
    }
);



            modelBuilder.Entity<VoogdZwemmer>().HasData(new VoogdZwemmer
            {
                Id = 1,
                VoogdId = "zwemclub-ouder",
                ZwemmerId = "zwemclub-zwemmer",
                IsMailGestuurd = false
            });

            modelBuilder.Entity<TrainerGroep>().HasData(new TrainerGroep
            {
                Id = 1,
                TrainerId = "zwemclub-trainer",
                ZwemmerId = "zwemclub-zwemmer",
                DatumVanaf = new DateOnly(2026, 9, 1),
                DatumTot = new DateOnly(2027, 8, 31)
            });

            modelBuilder.Entity<VoogdZwemmer>().HasData(
                new VoogdZwemmer
                {
                    Id = 2,
                    VoogdId = "zwemclub-ouder-2",
                    ZwemmerId = "zwemclub-zwemmer-2",
                    IsMailGestuurd = false
                },
                new VoogdZwemmer
                {
                    Id = 3,
                    VoogdId = "zwemclub-ouder-3",
                    ZwemmerId = "zwemclub-zwemmer-3",
                    IsMailGestuurd = false
                },
                new VoogdZwemmer
                {
                    Id = 4,
                    VoogdId = "zwemclub-ouder-4",
                    ZwemmerId = "zwemclub-zwemmer-4",
                    IsMailGestuurd = false
                },
                new VoogdZwemmer
                {
                    Id = 5,
                    VoogdId = "zwemclub-ouder-2",
                    ZwemmerId = "zwemclub-zwemmer-5",
                    IsMailGestuurd = false
                },
                new VoogdZwemmer
                {
                    Id = 6,
                    VoogdId = "zwemclub-ouder-3",
                    ZwemmerId = "zwemclub-zwemmer-6",
                    IsMailGestuurd = false
                });

            modelBuilder.Entity<TrainerGroep>().HasData(
                new TrainerGroep
                {
                    Id = 2,
                    TrainerId = "zwemclub-trainer-2",
                    ZwemmerId = "zwemclub-zwemmer-2",
                    DatumVanaf = new DateOnly(2026, 9, 1),
                    DatumTot = new DateOnly(2027, 8, 31)
                },
                new TrainerGroep
                {
                    Id = 3,
                    TrainerId = "zwemclub-trainer-2",
                    ZwemmerId = "zwemclub-zwemmer-3",
                    DatumVanaf = new DateOnly(2026, 9, 1),
                    DatumTot = new DateOnly(2027, 8, 31)
                },
                new TrainerGroep
                {
                    Id = 4,
                    TrainerId = "zwemclub-trainer-3",
                    ZwemmerId = "zwemclub-zwemmer-4",
                    DatumVanaf = new DateOnly(2026, 9, 1),
                    DatumTot = new DateOnly(2027, 8, 31)
                },
                new TrainerGroep
                {
                    Id = 5,
                    TrainerId = "zwemclub-trainer-3",
                    ZwemmerId = "zwemclub-zwemmer-5",
                    DatumVanaf = new DateOnly(2026, 9, 1),
                    DatumTot = new DateOnly(2027, 8, 31)
                },
                new TrainerGroep
                {
                    Id = 6,
                    TrainerId = "zwemclub-trainer-2",
                    ZwemmerId = "zwemclub-zwemmer-6",
                    DatumVanaf = new DateOnly(2026, 9, 1),
                    DatumTot = new DateOnly(2027, 8, 31)
                });

            modelBuilder.Entity<Parameter>().HasData(new Parameter { Id = 1, Naam = "Clubnaam", Waarde = "Zwemclub" });

            

            
            


            modelBuilder.Entity<CustomUser>().HasData(
    // Ouders
    new CustomUser
    {
        Id = "zwemclub-ouder-5",
        UserName = "zwemclub-ouder-5",
        NormalizedUserName = "ZWEMCLUB-OUDER-5",
        Email = "ouder5@test.be",
        NormalizedEmail = "OUDER5@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Peter",
        Naam = "Janssens",
        Geboortedatum = new DateOnly(1978, 8, 21),
        UniekNummer = "ZC-0022",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "ouder-5-security-v1",
        ConcurrencyStamp = "ouder-5-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-ouder-6",
        UserName = "zwemclub-ouder-6",
        NormalizedUserName = "ZWEMCLUB-OUDER-6",
        Email = "ouder6@test.be",
        NormalizedEmail = "OUDER6@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Sofie",
        Naam = "Peeters",
        Geboortedatum = new DateOnly(1983, 3, 14),
        UniekNummer = "ZC-0023",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "ouder-6-security-v1",
        ConcurrencyStamp = "ouder-6-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-ouder-7",
        UserName = "zwemclub-ouder-7",
        NormalizedUserName = "ZWEMCLUB-OUDER-7",
        Email = "ouder7@test.be",
        NormalizedEmail = "OUDER7@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Tom",
        Naam = "Vermeulen",
        Geboortedatum = new DateOnly(1980, 6, 9),
        UniekNummer = "ZC-0024",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "ouder-7-security-v1",
        ConcurrencyStamp = "ouder-7-concurrency-v1"
    },

    // Kinderen
    new CustomUser
    {
        Id = "zwemclub-zwemmer-12",
        UserName = "zwemclub-zwemmer-12",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-12",
        Email = "zwemmer12@test.be",
        NormalizedEmail = "ZWEMMER12@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Thomas",
        Naam = "Janssens",
        Geboortedatum = new DateOnly(2013, 6, 10),
        UniekNummer = "ZC-0025",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-12-security-v1",
        ConcurrencyStamp = "zwemmer-12-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-13",
        UserName = "zwemclub-zwemmer-13",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-13",
        Email = "zwemmer13@test.be",
        NormalizedEmail = "ZWEMMER13@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Emma",
        Naam = "Janssens",
        Geboortedatum = new DateOnly(2015, 2, 17),
        UniekNummer = "ZC-0026",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-13-security-v1",
        ConcurrencyStamp = "zwemmer-13-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-14",
        UserName = "zwemclub-zwemmer-14",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-14",
        Email = "zwemmer14@test.be",
        NormalizedEmail = "ZWEMMER14@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Lucas",
        Naam = "Peeters",
        Geboortedatum = new DateOnly(2011, 9, 8),
        UniekNummer = "ZC-0027",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-14-security-v1",
        ConcurrencyStamp = "zwemmer-14-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-15",
        UserName = "zwemclub-zwemmer-15",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-15",
        Email = "zwemmer15@test.be",
        NormalizedEmail = "ZWEMMER15@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Julie",
        Naam = "Peeters",
        Geboortedatum = new DateOnly(2014, 11, 23),
        UniekNummer = "ZC-0028",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-15-security-v1",
        ConcurrencyStamp = "zwemmer-15-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-16",
        UserName = "zwemclub-zwemmer-16",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-16",
        Email = "zwemmer16@test.be",
        NormalizedEmail = "ZWEMMER16@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Noah",
        Naam = "Vermeulen",
        Geboortedatum = new DateOnly(2013, 1, 5),
        UniekNummer = "ZC-0029",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-16-security-v1",
        ConcurrencyStamp = "zwemmer-16-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-17",
        UserName = "zwemclub-zwemmer-17",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-17",
        Email = "zwemmer17@test.be",
        NormalizedEmail = "ZWEMMER17@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Mila",
        Naam = "Vermeulen",
        Geboortedatum = new DateOnly(2016, 7, 19),
        UniekNummer = "ZC-0030",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-17-security-v1",
        ConcurrencyStamp = "zwemmer-17-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-18",
        UserName = "zwemclub-zwemmer-18",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-18",
        Email = "zwemmer18@test.be",
        NormalizedEmail = "ZWEMMER18@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Liam",
        Naam = "Vermeulen",
        Geboortedatum = new DateOnly(2012, 4, 12),
        UniekNummer = "ZC-0031",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-18-security-v1",
        ConcurrencyStamp = "zwemmer-18-concurrency-v1"
    },
    new CustomUser
    {
        Id = "zwemclub-zwemmer-19",
        UserName = "zwemclub-zwemmer-19",
        NormalizedUserName = "ZWEMCLUB-ZWEMMER-19",
        Email = "zwemmer19@test.be",
        NormalizedEmail = "ZWEMMER19@TEST.BE",
        EmailConfirmed = true,
        Voornaam = "Matske",
        Naam = "Springers",
        GeslachtId=1,
        Geboortedatum = new DateOnly(2012, 4, 12),
        UniekNummer = "ZC-0032",
        IsActief = true,
        IsVerwijderd = false,
        SecurityStamp = "zwemmer-19-security-v1",
        ConcurrencyStamp = "zwemmer-19-concurrency-v1"
    }
);

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
    // Nieuwe ouders
    new IdentityUserRole<string> { UserId = "zwemclub-ouder-5", RoleId = "rol-ouder" },
    new IdentityUserRole<string> { UserId = "zwemclub-ouder-6", RoleId = "rol-ouder" },
    new IdentityUserRole<string> { UserId = "zwemclub-ouder-7", RoleId = "rol-ouder" },

    // Nieuwe zwemmers
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-12", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-13", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-14", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-15", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-16", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-17", RoleId = "rol-zwemmer" },
    new IdentityUserRole<string> { UserId = "zwemclub-zwemmer-18", RoleId = "rol-zwemmer" }
);

            modelBuilder.Entity<VoogdZwemmer>().HasData(
                new VoogdZwemmer
                {
                    Id = 7,
                    VoogdId = "zwemclub-ouder-5",
                    ZwemmerId = "zwemclub-zwemmer-12",
                    IsMailGestuurd = false
                }
            );

            modelBuilder.Entity<Mail>().HasData(
                new Mail
                {
                    Id=15,
                    Naam = "WachtwoordInstellenZwemmer",
                    Onderwerp = "Stel je wachtwoord in voor Zwemclub",
                    Body = "<p>Beste {{Voornaam}},</p><p>Je account ({{UniekNummer}}) is ontkoppeld. Stel via deze link je wachtwoord in: <a href=\"{{WachtwoordLink}}\">Wachtwoord instellen</a></p>",
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 16,
                    Naam = "InschrijvingWedstrijd",
                    Onderwerp = "Je bent ingeschreven voor een wedstrijd!",
                    Body = """
                        <p>Beste {{Voornaam}},</p>
                        <p>Je trainer heeft je ingeschreven voor een wedstrijd!
                        Hieronder vind je alle informatie over je inschrijving.</p>
                        <p>
                            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
                            <strong>Reeks:</strong> {{ReeksNaam}}<br/>
                            <strong>Datum:</strong> {{DatumWedstrijd}}<br/>
                            <strong>Startuur:</strong> {{Startuur}}<br/>
                            <strong>Locatie:</strong> {{Locatie}}
                        </p>
                        <p>Let op: je inschrijving is voorlopig en is nog niet definitief
                        bevestigd door je trainer.</p>
                        <p>Zodra je inschrijving definitief bevestigd is, ontvang je
                        hiervan een nieuwe e-mail.</p>
                        <p>Veel succes met de voorbereidingen!</p>
                        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
                        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 17,
                    Naam = "InschrijvingWedstrijdDefinitief",
                    Onderwerp = "Je wedstrijdinschrijving is definitief bevestigd!",
                    Body = """
                        <p>Beste {{Voornaam}},</p>
                        <p>Goed nieuws! Je inschrijving voor onderstaande wedstrijd
                        is definitief bevestigd door je trainer.</p>
                        <p>Hieronder vind je alle informatie over de wedstrijd.</p>
                        <p>
                            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
                            <strong>Reeks:</strong> {{ReeksNaam}}<br/>
                            <strong>Datum:</strong> {{DatumWedstrijd}}<br/>
                            <strong>Startuur:</strong> {{Startuur}}<br/>
                            <strong>Locatie:</strong> {{Locatie}}
                        </p>
                        <p>Je deelname is hiermee officieel bevestigd.</p>
                        <p>Zorg ervoor dat je tijdig aanwezig bent en voldoende
                        voorbereid aan de start verschijnt.</p>
                        <p>Veel succes en zwem ze!</p>
                        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
                        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 18,
                    Naam = "KindZestienJaar",
                    Onderwerp = "{{KindNaam}} is 16 jaar geworden",
                    Body = """
                        <p>Beste {{OuderNaam}},</p>
                        <p>{{KindNaam}} met unieke nummer:{{UniekNummer}} is 16 jaar geworden. Gelieve een eigen e-mailadres
                        en eventueel een gsm-nummer te koppelen aan het account. Het account zal ingesteld worden als een zwemmer account.
                        Dit wil zeggen dat u geen controle meer heeft over het account. U kan nog wel uw kind zijn wedstrijden bekijken, gewoon niet annuleren.</p>
                        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
                        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 20,
                    Naam = "WWReset",
                    Onderwerp = "Wachtwoord Resetten",
                    Body = """
                        <p>Beste {{Naam}},</p>
                        <p>Herstel uw wachtwoord met volgende link: {{WachtwoordResetLink}}</p>
                        <p>Deze link is 24 uur geldig.</p>
                        <p>Indien u deze mail niet heeft aangevraagd, gelieve deze te negeren.</p>
                        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
                        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 21,
                    Naam = "TrainerWedstrijdNotificatie",
                    Onderwerp = "Nieuwe wedstrijd: {{Wedstrijd}}",
                    Body = """
                        <p>Beste,</p>

                        <p>We willen je graag informeren over een aankomende zwemwedstrijd waaraan je kunt deelnemen!</p>

                        <p><strong>Wedstrijdgegevens</strong></p>

                        <ul>
                        <li><strong>Wedstrijd:</strong> {{Wedstrijd}}</li>
                        <li><strong>Datum:</strong> {{WedstrijdDatum}}</li>
                        <li><strong>Locatie:</strong> {{Locatie}}</li>
                        <li><strong>Adres:</strong> {{Adres}}</li>
                        </ul>

                        <p><strong>Inschrijven</strong></p>

                        <p>Wil je deelnemen aan deze wedstrijd? Bespreek je deelname met je trainer, zodat je tijdig ingeschreven kunt worden.</p>

                        <p>De deadline voor inschrijvingen is <strong>{{DeadlineInschrijven}}</strong>. Zorg ervoor dat je tijdig laat weten of je wilt deelnemen.</p>

                        <p>Meer informatie over de wedstrijd vind je via onderstaande link:</p>

                        <p><a href="{{WedstrijdUrl}}">Bekijk de wedstrijdinformatie</a></p>

                        <p>We hopen je te mogen verwelkomen op deze wedstrijd en wensen je alvast veel succes!</p>

                        <p>Sportieve groeten,<br>
                        Het Zwemclub-team</p>
                        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
                new Mail
                {
                    Id = 22,
                    Naam = "InschrijvingWedstrijdVoogd",
                    Onderwerp = "Uw kind is ingeschreven voor een wedstrijd",
                    Body = """
        <p>Beste {{Voornaam}},</p>

        <p>We willen u graag informeren dat uw kind door de trainer
        werd ingeschreven voor een zwemwedstrijd.</p>

        <p>Hieronder vindt u de informatie over de voorlopige inschrijving:</p>

        <p>
            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
            <strong>Reeks:</strong> {{ReeksNaam}}<br/>
            <strong>Datum:</strong> {{DatumWedstrijd}}<br/>
            <strong>Startuur:</strong> {{Startuur}}<br/>
            <strong>Locatie:</strong> {{Locatie}}
        </p>

        <p>Let op: deze inschrijving is voorlopig en moet nog definitief
        bevestigd worden door de trainer.</p>

        <p>Zodra de inschrijving definitief bevestigd is, ontvangt u
        hiervan een nieuwe e-mail.</p>

        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
        """,
                    IsSjabloon = true,
                    IsVerwijderd = false
                },
new Mail
{
    Id = 23,
    Naam = "InschrijvingWedstrijdDefinitiefVoogd",
    Onderwerp = "De wedstrijdinschrijving van uw kind is definitief bevestigd",
    Body = """
        <p>Beste {{Voornaam}},</p>

        <p>Goed nieuws! De inschrijving van uw kind voor onderstaande
        zwemwedstrijd werd definitief bevestigd door de trainer.</p>

        <p>Hieronder vindt u alle informatie over de wedstrijd:</p>

        <p>
            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
            <strong>Reeks:</strong> {{ReeksNaam}}<br/>
            <strong>Datum:</strong> {{DatumWedstrijd}}<br/>
            <strong>Startuur:</strong> {{Startuur}}<br/>
            <strong>Locatie:</strong> {{Locatie}}
        </p>

        <p>De deelname van uw kind is hiermee officieel bevestigd.</p>

        <p>Gelieve ervoor te zorgen dat uw kind tijdig aanwezig is.</p>

        <p>Veel succes!</p>

        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
        """,
    IsSjabloon = true,
    IsVerwijderd = false
}, new Mail
{
    Id = 24,
    Naam = "AnnuleringWedstrijdTrainer",
    Onderwerp = "Een zwemmer heeft een wedstrijdinschrijving geannuleerd",
    Body = """
        <p>Beste,</p>

        <p>We willen u informeren dat de inschrijving van {{ZwemmerNaam}}
        geannuleerd is.</p>

        <p>
            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
            <strong>Datum:</strong> {{WedstrijdDatum}}<br/>
            <strong>Reeks:</strong> {{Reeks}}<br/>
            <strong>Locatie:</strong> {{Locatie}}<br/>
            <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>
            <strong>Reden:</strong> {{Reden}}
        </p>

        <p>Gelieve hiermee rekening te houden bij de verdere wedstrijdplanning.</p>

        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
        """,
    IsSjabloon = true,
    IsVerwijderd = false
}, new Mail
{
    Id = 25,
    Naam = "AnnuleringWedstrijdVoogd",
    Onderwerp = "Uw kind heeft een wedstrijdinschrijving geannuleerd",
    Body = """
        <p>Beste {{Voornaam}},</p>

        <p>We willen u informeren dat uw kind {{ZwemmerNaam}}
        de volgende wedstrijdinschrijving heeft geannuleerd.</p>

        <p>
            <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>
            <strong>Datum:</strong> {{WedstrijdDatum}}<br/>
            <strong>Reeks:</strong> {{Reeks}}<br/>
            <strong>Locatie:</strong> {{Locatie}}<br/>
            <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>
            <strong>Reden:</strong> {{Reden}}
        </p>

        <p>De trainer werd eveneens op de hoogte gebracht van deze annulering.</p>

        <p>Sportieve groeten,<br/>Het Zwemclub-team</p>
        """,
    IsSjabloon = true,
    IsVerwijderd = false
}, new Mail
{
    Id = 26,
    Naam = "NietGekoppeldeZwemmersWeekoverzicht",
    Onderwerp = "Wekelijks overzicht - Kinderen en zwemmers zonder trainer",
    Body = """
        <p>Beste trainer,</p>

        <p>
            Hierbij ontvangt u het wekelijkse overzicht van de kinderen
            en zwemmers die momenteel nog niet aan een trainer gekoppeld zijn.
        </p>

        <p>
            Op dit moment zijn er <strong>{{AantalZwemmers}}</strong>
            kinderen en zwemmers zonder toegewezen trainer.
        </p>

        <p><strong>Overzicht:</strong></p>

        <pre style="font-family: Arial, sans-serif; white-space: pre-wrap;">{{ZwemmersLijst}}</pre>

        <p>
            We vragen u om dit overzicht na te kijken en waar nodig
            rekening te houden met deze kinderen en zwemmers bij de
            verdeling over de trainersgroepen.
        </p>

        <p>
            Dit overzicht wordt automatisch wekelijks verstuurd
            ter ondersteuning van de trainerswerking.
        </p>

        <p>
            Sportieve groeten,<br/>
            Het Zwemclub-team
        </p>
        """,
    IsSjabloon = true,
    IsVerwijderd = false
}
                );



            //soft deletes
            modelBuilder.Entity<CustomUser>().HasQueryFilter(u => u.IsVerwijderd != true);
            modelBuilder.Entity<Wedstrijd>().HasQueryFilter(w => !w.IsVerwijderd);
            modelBuilder.Entity<WedstrijdReeks>().HasQueryFilter(r => !r.IsVerwijderd);
            modelBuilder.Entity<InschrijvingWedstrijd>().HasQueryFilter(i => !i.IsVerwijderd);
            modelBuilder.Entity<Plaats>().HasQueryFilter(p => !p.IsVerwijderd);
            modelBuilder.Entity<Geslacht>().HasQueryFilter(g => !g.IsVerwijderd);
            modelBuilder.Entity<ReeksType>().HasQueryFilter(r => !r.IsVerwijderd);
            modelBuilder.Entity<Mail>().HasQueryFilter(m => !m.IsVerwijderd);
            modelBuilder.Entity<TrainerGroep>()
                .HasQueryFilter(t => t.Trainer.IsVerwijderd != true && t.Zwemmer.IsVerwijderd != true);

            modelBuilder.Entity<VoogdZwemmer>()
                .HasQueryFilter(v => v.Voogd.IsVerwijderd != true && v.Zwemmer.IsVerwijderd != true);

            modelBuilder.Entity<Mail>()
            .HasIndex(m => m.Naam)
            .IsUnique()
            .HasFilter("[IsVerwijderd] = 0");

            modelBuilder.Entity<CustomUser>()
                .HasIndex(u => u.FederatieNummer)
                .IsUnique()
                .HasFilter("[FederatieNummer] IS NOT NULL");

            modelBuilder.Entity<EmailQueue>()
                .HasIndex(e => new { e.IsVerzonden, e.VolgendePoging });
        }
    }
}
