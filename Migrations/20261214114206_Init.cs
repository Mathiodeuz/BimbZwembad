using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactBerichten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Onderwerp = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Bericht = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    VerzondenOp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AfzenderIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBeantwoord = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactBerichten", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Geslacht",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Geslacht", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Onderwerp = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsSjabloon = table.Column<bool>(type: "bit", nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Waarde = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parameter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plaats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Straat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    HuisNummer = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Postcode = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Gemeente = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Land = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plaats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReeksType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReeksType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VerzondenMail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Onderwerp = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Ontvanger = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    SjabloonNaam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    VerzendDatum = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerzondenMail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Voornaam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Geboortedatum = table.Column<DateOnly>(type: "date", nullable: true),
                    GeslachtId = table.Column<int>(type: "int", nullable: true),
                    UniekNummer = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FederatieNummer = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ProfielFoto = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActief = table.Column<bool>(type: "bit", nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Geslacht_GeslachtId",
                        column: x => x.GeslachtId,
                        principalTable: "Geslacht",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Wedstrijd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Datum = table.Column<DateOnly>(type: "date", nullable: false),
                    DeadlineInschrijven = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UrlWedstrijd = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PlaatsId = table.Column<int>(type: "int", nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wedstrijd", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wedstrijd_Plaats_PlaatsId",
                        column: x => x.PlaatsId,
                        principalTable: "Plaats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainerGroep",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ZwemmerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    DatumVanaf = table.Column<DateOnly>(type: "date", nullable: false),
                    DatumTot = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerGroep", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainerGroep_AspNetUsers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TrainerGroep_AspNetUsers_ZwemmerId",
                        column: x => x.ZwemmerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VoogdZwemmer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VoogdId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ZwemmerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    IsMailGestuurd = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoogdZwemmer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoogdZwemmer_AspNetUsers_VoogdId",
                        column: x => x.VoogdId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VoogdZwemmer_AspNetUsers_ZwemmerId",
                        column: x => x.ZwemmerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WedstrijdReeks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GeslachtId = table.Column<int>(type: "int", nullable: false),
                    ReeksTypeId = table.Column<int>(type: "int", nullable: false),
                    WedstrijdId = table.Column<int>(type: "int", nullable: false),
                    Startuur = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    MaxAantalInschrijvingen = table.Column<int>(type: "int", nullable: false),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WedstrijdReeks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WedstrijdReeks_Geslacht_GeslachtId",
                        column: x => x.GeslachtId,
                        principalTable: "Geslacht",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WedstrijdReeks_ReeksType_ReeksTypeId",
                        column: x => x.ReeksTypeId,
                        principalTable: "ReeksType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WedstrijdReeks_Wedstrijd_WedstrijdId",
                        column: x => x.WedstrijdId,
                        principalTable: "Wedstrijd",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InschrijvingWedstrijd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZwemmerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TrainerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    WedstrijdReeksId = table.Column<int>(type: "int", nullable: false),
                    DatumInschrijving = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumAnnulatie = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RedenAnnulatie = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DatumDefinitief = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BehaaldeTijd = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    BehaaldePlaats = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsVerwijderd = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InschrijvingWedstrijd", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InschrijvingWedstrijd_AspNetUsers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InschrijvingWedstrijd_AspNetUsers_ZwemmerId",
                        column: x => x.ZwemmerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InschrijvingWedstrijd_WedstrijdReeks_WedstrijdReeksId",
                        column: x => x.WedstrijdReeksId,
                        principalTable: "WedstrijdReeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "rol-kind", "rol-kind-v1", "Kind", "KIND" },
                    { "rol-ouder", "rol-ouder-v1", "Ouder", "OUDER" },
                    { "rol-trainer", "rol-trainer-v1", "Trainer", "TRAINER" },
                    { "rol-voorzitter", "rol-voorzitter-v1", "Voorzitter", "VOORZITTER" },
                    { "rol-zwemmer", "rol-zwemmer-v1", "Zwemmer", "ZWEMMER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FederatieNummer", "Geboortedatum", "GeslachtId", "IsActief", "IsVerwijderd", "LockoutEnabled", "LockoutEnd", "Naam", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfielFoto", "SecurityStamp", "TwoFactorEnabled", "UniekNummer", "UserName", "Voornaam" },
                values: new object[,]
                {
                    { "zwemclub-ouder-5", 0, "ouder-5-concurrency-v1", "ouder5@test.be", true, null, new DateOnly(1978, 8, 21), null, true, false, false, null, "Janssens", "OUDER5@TEST.BE", "ZWEMCLUB-OUDER-5", null, null, false, null, "ouder-5-security-v1", false, "ZC-0022", "zwemclub-ouder-5", "Peter" },
                    { "zwemclub-ouder-6", 0, "ouder-6-concurrency-v1", "ouder6@test.be", true, null, new DateOnly(1983, 3, 14), null, true, false, false, null, "Peeters", "OUDER6@TEST.BE", "ZWEMCLUB-OUDER-6", null, null, false, null, "ouder-6-security-v1", false, "ZC-0023", "zwemclub-ouder-6", "Sofie" },
                    { "zwemclub-ouder-7", 0, "ouder-7-concurrency-v1", "ouder7@test.be", true, null, new DateOnly(1980, 6, 9), null, true, false, false, null, "Vermeulen", "OUDER7@TEST.BE", "ZWEMCLUB-OUDER-7", null, null, false, null, "ouder-7-security-v1", false, "ZC-0024", "zwemclub-ouder-7", "Tom" },
                    { "zwemclub-zwemmer-12", 0, "zwemmer-12-concurrency-v1", "zwemmer12@test.be", true, null, new DateOnly(2013, 6, 10), null, true, false, false, null, "Janssens", "ZWEMMER12@TEST.BE", "ZWEMCLUB-ZWEMMER-12", null, null, false, null, "zwemmer-12-security-v1", false, "ZC-0025", "zwemclub-zwemmer-12", "Thomas" },
                    { "zwemclub-zwemmer-13", 0, "zwemmer-13-concurrency-v1", "zwemmer13@test.be", true, null, new DateOnly(2015, 2, 17), null, true, false, false, null, "Janssens", "ZWEMMER13@TEST.BE", "ZWEMCLUB-ZWEMMER-13", null, null, false, null, "zwemmer-13-security-v1", false, "ZC-0026", "zwemclub-zwemmer-13", "Emma" },
                    { "zwemclub-zwemmer-14", 0, "zwemmer-14-concurrency-v1", "zwemmer14@test.be", true, null, new DateOnly(2011, 9, 8), null, true, false, false, null, "Peeters", "ZWEMMER14@TEST.BE", "ZWEMCLUB-ZWEMMER-14", null, null, false, null, "zwemmer-14-security-v1", false, "ZC-0027", "zwemclub-zwemmer-14", "Lucas" },
                    { "zwemclub-zwemmer-15", 0, "zwemmer-15-concurrency-v1", "zwemmer15@test.be", true, null, new DateOnly(2014, 11, 23), null, true, false, false, null, "Peeters", "ZWEMMER15@TEST.BE", "ZWEMCLUB-ZWEMMER-15", null, null, false, null, "zwemmer-15-security-v1", false, "ZC-0028", "zwemclub-zwemmer-15", "Julie" },
                    { "zwemclub-zwemmer-16", 0, "zwemmer-16-concurrency-v1", "zwemmer16@test.be", true, null, new DateOnly(2013, 1, 5), null, true, false, false, null, "Vermeulen", "ZWEMMER16@TEST.BE", "ZWEMCLUB-ZWEMMER-16", null, null, false, null, "zwemmer-16-security-v1", false, "ZC-0029", "zwemclub-zwemmer-16", "Noah" },
                    { "zwemclub-zwemmer-17", 0, "zwemmer-17-concurrency-v1", "zwemmer17@test.be", true, null, new DateOnly(2016, 7, 19), null, true, false, false, null, "Vermeulen", "ZWEMMER17@TEST.BE", "ZWEMCLUB-ZWEMMER-17", null, null, false, null, "zwemmer-17-security-v1", false, "ZC-0030", "zwemclub-zwemmer-17", "Mila" },
                    { "zwemclub-zwemmer-18", 0, "zwemmer-18-concurrency-v1", "zwemmer18@test.be", true, null, new DateOnly(2012, 4, 12), null, true, false, false, null, "Vermeulen", "ZWEMMER18@TEST.BE", "ZWEMCLUB-ZWEMMER-18", null, null, false, null, "zwemmer-18-security-v1", false, "ZC-0031", "zwemclub-zwemmer-18", "Liam" }
                });

            migrationBuilder.InsertData(
                table: "Geslacht",
                columns: new[] { "Id", "IsVerwijderd", "Naam" },
                values: new object[,]
                {
                    { 1, false, "Man" },
                    { 2, false, "Vrouw" },
                    { 3, false, "Andere" }
                });

            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[,]
                {
                    { 15, "<p>Beste {{Voornaam}},</p><p>Je account ({{UniekNummer}}) is ontkoppeld. Stel via deze link je wachtwoord in: <a href=\"{{WachtwoordLink}}\">Wachtwoord instellen</a></p>", true, false, "WachtwoordInstellenZwemmer", "Stel je wachtwoord in voor Zwemclub" },
                    { 16, "<p>Beste {{Voornaam}},</p>\r\n<p>Je trainer heeft je ingeschreven voor een wedstrijd!\r\nHieronder vind je alle informatie over je inschrijving.</p>\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n<p>Let op: je inschrijving is voorlopig en is nog niet definitief\r\nbevestigd door je trainer.</p>\r\n<p>Zodra je inschrijving definitief bevestigd is, ontvang je\r\nhiervan een nieuwe e-mail.</p>\r\n<p>Veel succes met de voorbereidingen!</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "InschrijvingWedstrijd", "Je bent ingeschreven voor een wedstrijd!" },
                    { 17, "<p>Beste {{Voornaam}},</p>\r\n<p>Goed nieuws! Je inschrijving voor onderstaande wedstrijd\r\nis definitief bevestigd door je trainer.</p>\r\n<p>Hieronder vind je alle informatie over de wedstrijd.</p>\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n<p>Je deelname is hiermee officieel bevestigd.</p>\r\n<p>Zorg ervoor dat je tijdig aanwezig bent en voldoende\r\nvoorbereid aan de start verschijnt.</p>\r\n<p>Veel succes en zwem ze!</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "InschrijvingWedstrijdDefinitief", "Je wedstrijdinschrijving is definitief bevestigd!" },
                    { 18, "<p>Beste {{OuderNaam}},</p>\r\n<p>{{KindNaam}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "KindZestienJaar", "{{KindNaam}} is 16 jaar geworden" },
                    { 19, "<p>Beste {{Naam}},</p>\r\n<p>De wedstrijd {{Wedstrijd}} heeft u geannuleerd met reden {{AnnulatieReden}}.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "AnnuleringWedstrijd", "Annulering wedstrijd: {{Wedstrijd}}" },
                    { 20, "<p>Beste {{Naam}},</p>\r\n<p>Herstel uw wachtwoord met volgende link: {{WachtwoordResetLink}}</p>\r\n<p>Deze link is 24 uur geldig.</p>\r\n<p>Indien u deze mail niet heeft aangevraagd, gelieve deze te negeren.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "WWReset", "Wachtwoord Resetten" },
                    { 21, "<p>Beste,</p>\r\n\r\n<p>We willen je graag informeren over een aankomende zwemwedstrijd waaraan je kunt deelnemen!</p>\r\n\r\n<p><strong>Wedstrijdgegevens</strong></p>\r\n\r\n<ul>\r\n<li><strong>Wedstrijd:</strong> {{Wedstrijd}}</li>\r\n<li><strong>Datum:</strong> {{WedstrijdDatum}}</li>\r\n<li><strong>Locatie:</strong> {{Locatie}}</li>\r\n<li><strong>Adres:</strong> {{Adres}}</li>\r\n</ul>\r\n\r\n<p><strong>Inschrijven</strong></p>\r\n\r\n<p>Wil je deelnemen aan deze wedstrijd? Bespreek je deelname met je trainer, zodat je tijdig ingeschreven kunt worden.</p>\r\n\r\n<p>De deadline voor inschrijvingen is <strong>{{DeadlineInschrijven}}</strong>. Zorg ervoor dat je tijdig laat weten of je wilt deelnemen.</p>\r\n\r\n<p>Meer informatie over de wedstrijd vind je via onderstaande link:</p>\r\n\r\n<p><a href=\"{{WedstrijdUrl}}\">Bekijk de wedstrijdinformatie</a></p>\r\n\r\n<p>We hopen je te mogen verwelkomen op deze wedstrijd en wensen je alvast veel succes!</p>\r\n\r\n<p>Sportieve groeten,<br>\r\nHet Zwemclub-team</p>", true, false, "TrainerWedstrijdNotificatie", "Nieuwe wedstrijd: {{Wedstrijd}}" }
                });

            migrationBuilder.InsertData(
                table: "Parameter",
                columns: new[] { "Id", "Naam", "Waarde" },
                values: new object[] { 1, "Clubnaam", "Zwemclub" });

            migrationBuilder.InsertData(
                table: "Plaats",
                columns: new[] { "Id", "Gemeente", "HuisNummer", "IsVerwijderd", "Land", "Naam", "Postcode", "Straat" },
                values: new object[] { 1, "Leuven", "6", false, "België", "Sportoase Leuven", "3001", "Philipssite" });

            migrationBuilder.InsertData(
                table: "ReeksType",
                columns: new[] { "Id", "IsVerwijderd", "Naam" },
                values: new object[,]
                {
                    { 1, false, "50 meter vrije slag" },
                    { 2, false, "100 meter schoolslag" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "rol-ouder", "zwemclub-ouder-5" },
                    { "rol-ouder", "zwemclub-ouder-6" },
                    { "rol-ouder", "zwemclub-ouder-7" },
                    { "rol-zwemmer", "zwemclub-zwemmer-12" },
                    { "rol-zwemmer", "zwemclub-zwemmer-13" },
                    { "rol-zwemmer", "zwemclub-zwemmer-14" },
                    { "rol-zwemmer", "zwemclub-zwemmer-15" },
                    { "rol-zwemmer", "zwemclub-zwemmer-16" },
                    { "rol-zwemmer", "zwemclub-zwemmer-17" },
                    { "rol-zwemmer", "zwemclub-zwemmer-18" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FederatieNummer", "Geboortedatum", "GeslachtId", "IsActief", "IsVerwijderd", "LockoutEnabled", "LockoutEnd", "Naam", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfielFoto", "SecurityStamp", "TwoFactorEnabled", "UniekNummer", "UserName", "Voornaam" },
                values: new object[,]
                {
                    { "zwemclub-ouder", 0, "ouder-concurrency-v1", "ouder@zwemclub.example", false, null, new DateOnly(1985, 3, 12), 2, true, false, false, null, "Peeters", "OUDER@ZWEMCLUB.EXAMPLE", "OUDER@ZWEMCLUB.EXAMPLE", null, null, false, null, "ouder-security-v1", false, "ZC-0001", "ouder@zwemclub.example", "Sofie" },
                    { "zwemclub-ouder-2", 0, "ouder-2-concurrency-v1", "ouder-2@zwemclub.example", false, null, new DateOnly(1982, 5, 10), 1, true, false, false, null, "De Smet", "OUDER-2@ZWEMCLUB.EXAMPLE", "OUDER-2@ZWEMCLUB.EXAMPLE", null, null, false, null, "ouder-2-security-v1", false, "ZC-0010", "ouder-2@zwemclub.example", "Koen" },
                    { "zwemclub-ouder-3", 0, "ouder-3-concurrency-v1", "ouder-3@zwemclub.example", false, null, new DateOnly(1984, 8, 16), 2, true, false, false, null, "Willems", "OUDER-3@ZWEMCLUB.EXAMPLE", "OUDER-3@ZWEMCLUB.EXAMPLE", null, null, false, null, "ouder-3-security-v1", false, "ZC-0011", "ouder-3@zwemclub.example", "Sara" },
                    { "zwemclub-ouder-4", 0, "ouder-4-concurrency-v1", "ouder-4@zwemclub.example", false, null, new DateOnly(1983, 12, 7), 3, true, false, false, null, "Maes", "OUDER-4@ZWEMCLUB.EXAMPLE", "OUDER-4@ZWEMCLUB.EXAMPLE", null, null, false, null, "ouder-4-security-v1", false, "ZC-0012", "ouder-4@zwemclub.example", "Robin" },
                    { "zwemclub-trainer", 0, "trainer-concurrency-v1", "trainer@zwemclub.example", false, null, null, 1, true, false, false, null, "Janssens", "TRAINER@ZWEMCLUB.EXAMPLE", "TRAINER@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-security-v1", false, "ZC-0003", "trainer@zwemclub.example", "Bram" },
                    { "zwemclub-trainer-2", 0, "trainer-2-concurrency-v1", "trainer-2@zwemclub.example", false, null, new DateOnly(1990, 3, 25), 2, true, false, false, null, "Van den Broeck", "TRAINER-2@ZWEMCLUB.EXAMPLE", "TRAINER-2@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-2-security-v1", false, "ZC-0013", "trainer-2@zwemclub.example", "Julie" },
                    { "zwemclub-trainer-3", 0, "trainer-3-concurrency-v1", "trainer-3@zwemclub.example", false, null, new DateOnly(1988, 10, 12), 1, true, false, false, null, "Verstraeten", "TRAINER-3@ZWEMCLUB.EXAMPLE", "TRAINER-3@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-3-security-v1", false, "ZC-0014", "trainer-3@zwemclub.example", "Tom" },
                    { "zwemclub-trainer-4", 0, "trainer-4-concurrency-v1", "trainer-4@zwemclub.example", false, null, new DateOnly(1992, 4, 12), 2, true, false, false, null, "Peeters", "TRAINER-4@ZWEMCLUB.EXAMPLE", "TRAINER-4@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-4-security-v1", false, "ZC-0015", "trainer-4@zwemclub.example", "Sarah" },
                    { "zwemclub-trainer-5", 0, "trainer-5-concurrency-v1", "trainer-5@zwemclub.example", false, null, new DateOnly(1987, 8, 21), 1, true, false, false, null, "Dubois", "TRAINER-5@ZWEMCLUB.EXAMPLE", "TRAINER-5@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-5-security-v1", false, "ZC-0016", "trainer-5@zwemclub.example", "Thomas" },
                    { "zwemclub-voorzitter", 0, "voorzitter-concurrency-v1", "voorzitter@zwemclub.example", false, null, null, 2, true, false, false, null, "Vermeulen", "VOORZITTER@ZWEMCLUB.EXAMPLE", "VOORZITTER@ZWEMCLUB.EXAMPLE", null, null, false, null, "voorzitter-security-v1", false, "ZC-0004", "voorzitter@zwemclub.example", "An" },
                    { "zwemclub-zwemmer", 0, "zwemmer-concurrency-v1", "zwemmer@zwemclub.example", false, "VZF-0002", new DateOnly(2012, 6, 20), 1, true, false, false, null, "Peeters", "ZWEMMER@ZWEMCLUB.EXAMPLE", "ZWEMMER@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-security-v1", false, "ZC-0002", "zwemmer@zwemclub.example", "Noah" },
                    { "zwemclub-zwemmer-10", 0, "zwemmer-10-concurrency-v1", "zwemmer-10@zwemclub.example", false, "VZF-0020", new DateOnly(2013, 3, 17), 2, true, false, false, null, "Maes", "ZWEMMER-10@ZWEMCLUB.EXAMPLE", "ZWEMMER-10@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-10-security-v1", false, "ZC-0020", "zwemmer-10@zwemclub.example", "Ella" },
                    { "zwemclub-zwemmer-11", 0, "zwemmer-11-concurrency-v1", "zwemmer-11@zwemclub.example", false, "VZF-0021", new DateOnly(2012, 12, 6), 1, true, false, false, null, "Claes", "ZWEMMER-11@ZWEMCLUB.EXAMPLE", "ZWEMMER-11@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-11-security-v1", false, "ZC-0021", "zwemmer-11@zwemclub.example", "Finn" },
                    { "zwemclub-zwemmer-19", 0, "zwemmer-19-concurrency-v1", "zwemmer19@test.be", true, null, new DateOnly(2012, 4, 12), 1, true, false, false, null, "Springers", "ZWEMMER19@TEST.BE", "ZWEMCLUB-ZWEMMER-19", null, null, false, null, "zwemmer-19-security-v1", false, "ZC-0032", "zwemclub-zwemmer-19", "Matske" },
                    { "zwemclub-zwemmer-2", 0, "zwemmer-2-concurrency-v1", "zwemmer-2@zwemclub.example", false, "VZF-0005", new DateOnly(2011, 2, 14), 1, true, false, false, null, "De Smet", "ZWEMMER-2@ZWEMCLUB.EXAMPLE", "ZWEMMER-2@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-2-security-v1", false, "ZC-0005", "zwemmer-2@zwemclub.example", "Lars" },
                    { "zwemclub-zwemmer-3", 0, "zwemmer-3-concurrency-v1", "zwemmer-3@zwemclub.example", false, "VZF-0006", new DateOnly(2012, 7, 9), 2, true, false, false, null, "Willems", "ZWEMMER-3@ZWEMCLUB.EXAMPLE", "ZWEMMER-3@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-3-security-v1", false, "ZC-0006", "zwemmer-3@zwemclub.example", "Emma" },
                    { "zwemclub-zwemmer-4", 0, "zwemmer-4-concurrency-v1", "zwemmer-4@zwemclub.example", false, "VZF-0007", new DateOnly(2011, 11, 3), 3, true, false, false, null, "Maes", "ZWEMMER-4@ZWEMCLUB.EXAMPLE", "ZWEMMER-4@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-4-security-v1", false, "ZC-0007", "zwemmer-4@zwemclub.example", "Alex" },
                    { "zwemclub-zwemmer-5", 0, "zwemmer-5-concurrency-v1", "zwemmer-5@zwemclub.example", false, "VZF-0008", new DateOnly(2013, 1, 18), 1, true, false, false, null, "Jacobs", "ZWEMMER-5@ZWEMCLUB.EXAMPLE", "ZWEMMER-5@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-5-security-v1", false, "ZC-0008", "zwemmer-5@zwemclub.example", "Milan" },
                    { "zwemclub-zwemmer-6", 0, "zwemmer-6-concurrency-v1", "zwemmer-6@zwemclub.example", false, "VZF-0009", new DateOnly(2012, 9, 22), 2, true, false, false, null, "Claes", "ZWEMMER-6@ZWEMCLUB.EXAMPLE", "ZWEMMER-6@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-6-security-v1", false, "ZC-0009", "zwemmer-6@zwemclub.example", "Louise" },
                    { "zwemclub-zwemmer-7", 0, "zwemmer-7-concurrency-v1", "zwemmer-7@zwemclub.example", false, "VZF-0017", new DateOnly(2013, 5, 14), 1, true, false, false, null, "Peeters", "ZWEMMER-7@ZWEMCLUB.EXAMPLE", "ZWEMMER-7@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-7-security-v1", false, "ZC-0017", "zwemmer-7@zwemclub.example", "Liam" },
                    { "zwemclub-zwemmer-8", 0, "zwemmer-8-concurrency-v1", "zwemmer-8@zwemclub.example", false, "VZF-0018", new DateOnly(2014, 1, 9), 2, true, false, false, null, "Willems", "ZWEMMER-8@ZWEMCLUB.EXAMPLE", "ZWEMMER-8@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-8-security-v1", false, "ZC-0018", "zwemmer-8@zwemclub.example", "Noor" },
                    { "zwemclub-zwemmer-9", 0, "zwemmer-9-concurrency-v1", "zwemmer-9@zwemclub.example", false, "VZF-0019", new DateOnly(2012, 10, 3), 1, false, false, false, null, "Jacobs", "ZWEMMER-9@ZWEMCLUB.EXAMPLE", "ZWEMMER-9@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-9-security-v1", false, "ZC-0019", "zwemmer-9@zwemclub.example", "Mats" }
                });

            migrationBuilder.InsertData(
                table: "VoogdZwemmer",
                columns: new[] { "Id", "IsMailGestuurd", "VoogdId", "ZwemmerId" },
                values: new object[] { 7, false, "zwemclub-ouder-5", "zwemclub-zwemmer-12" });

            migrationBuilder.InsertData(
                table: "Wedstrijd",
                columns: new[] { "Id", "Datum", "DeadlineInschrijven", "IsVerwijderd", "Naam", "PlaatsId", "UrlWedstrijd" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 11, 15), new DateTime(2026, 11, 8, 20, 0, 0, 0, DateTimeKind.Unspecified), false, "Zwemclub herfstmeeting", 1, null },
                    { 2, new DateOnly(2027, 1, 17), new DateTime(2027, 1, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), false, "Zwemclub wintermeeting", 1, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "rol-ouder", "zwemclub-ouder" },
                    { "rol-ouder", "zwemclub-ouder-2" },
                    { "rol-ouder", "zwemclub-ouder-3" },
                    { "rol-ouder", "zwemclub-ouder-4" },
                    { "rol-trainer", "zwemclub-trainer" },
                    { "rol-trainer", "zwemclub-trainer-2" },
                    { "rol-trainer", "zwemclub-trainer-3" },
                    { "rol-voorzitter", "zwemclub-voorzitter" },
                    { "rol-zwemmer", "zwemclub-zwemmer" },
                    { "rol-zwemmer", "zwemclub-zwemmer-2" },
                    { "rol-zwemmer", "zwemclub-zwemmer-3" },
                    { "rol-zwemmer", "zwemclub-zwemmer-4" },
                    { "rol-zwemmer", "zwemclub-zwemmer-5" },
                    { "rol-zwemmer", "zwemclub-zwemmer-6" }
                });

            migrationBuilder.InsertData(
                table: "TrainerGroep",
                columns: new[] { "Id", "DatumTot", "DatumVanaf", "TrainerId", "ZwemmerId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer", "zwemclub-zwemmer" },
                    { 2, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer-2", "zwemclub-zwemmer-2" },
                    { 3, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer-2", "zwemclub-zwemmer-3" },
                    { 4, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer-3", "zwemclub-zwemmer-4" },
                    { 5, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer-3", "zwemclub-zwemmer-5" },
                    { 6, new DateOnly(2027, 8, 31), new DateOnly(2026, 9, 1), "zwemclub-trainer-2", "zwemclub-zwemmer-6" }
                });

            migrationBuilder.InsertData(
                table: "VoogdZwemmer",
                columns: new[] { "Id", "IsMailGestuurd", "VoogdId", "ZwemmerId" },
                values: new object[,]
                {
                    { 1, false, "zwemclub-ouder", "zwemclub-zwemmer" },
                    { 2, false, "zwemclub-ouder-2", "zwemclub-zwemmer-2" },
                    { 3, false, "zwemclub-ouder-3", "zwemclub-zwemmer-3" },
                    { 4, false, "zwemclub-ouder-4", "zwemclub-zwemmer-4" },
                    { 5, false, "zwemclub-ouder-2", "zwemclub-zwemmer-5" },
                    { 6, false, "zwemclub-ouder-3", "zwemclub-zwemmer-6" }
                });

            migrationBuilder.InsertData(
                table: "WedstrijdReeks",
                columns: new[] { "Id", "GeslachtId", "IsVerwijderd", "MaxAantalInschrijvingen", "ReeksTypeId", "Startuur", "WedstrijdId" },
                values: new object[,]
                {
                    { 1, 1, false, 24, 1, "10:00", 1 },
                    { 2, 2, false, 24, 1, "10:15", 1 },
                    { 3, 3, false, 24, 1, "10:30", 1 },
                    { 4, 1, false, 24, 2, "11:00", 1 },
                    { 5, 2, false, 24, 2, "11:15", 1 },
                    { 6, 3, false, 24, 2, "11:30", 1 },
                    { 7, 1, false, 12, 1, "10:00", 2 },
                    { 8, 2, false, 12, 1, "10:30", 2 },
                    { 9, 3, false, 12, 2, "11:00", 2 },
                    { 10, 1, false, 16, 2, "11:00", 2 }
                });

            migrationBuilder.InsertData(
                table: "InschrijvingWedstrijd",
                columns: new[] { "Id", "BehaaldePlaats", "BehaaldeTijd", "DatumAnnulatie", "DatumDefinitief", "DatumInschrijving", "IsVerwijderd", "RedenAnnulatie", "TrainerId", "WedstrijdReeksId", "ZwemmerId" },
                values: new object[,]
                {
                    { 1, null, null, null, null, new DateTime(2026, 10, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, "zwemclub-zwemmer" },
                    { 2, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, "zwemclub-zwemmer" },
                    { 3, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, "zwemclub-zwemmer-2" },
                    { 4, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, "zwemclub-zwemmer-2" },
                    { 5, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, "zwemclub-zwemmer-3" },
                    { 6, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, "zwemclub-zwemmer-3" },
                    { 7, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, "zwemclub-zwemmer-4" },
                    { 8, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, "zwemclub-zwemmer-4" },
                    { 9, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, "zwemclub-zwemmer-5" },
                    { 10, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, "zwemclub-zwemmer-5" },
                    { 11, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, "zwemclub-zwemmer-6" },
                    { 12, null, null, null, new DateTime(2026, 10, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, "zwemclub-zwemmer-6" },
                    { 13, null, null, null, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), false, null, "zwemclub-trainer-2", 7, "zwemclub-zwemmer-2" },
                    { 14, null, null, null, new DateTime(2026, 12, 2, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), false, null, "zwemclub-trainer-2", 8, "zwemclub-zwemmer-3" },
                    { 15, null, null, new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), false, "Kan wegens omstandigheden niet deelnemen.", "zwemclub-trainer-2", 9, "zwemclub-zwemmer-6" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_FederatieNummer",
                table: "AspNetUsers",
                column: "FederatieNummer",
                unique: true,
                filter: "[FederatieNummer] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_GeslachtId",
                table: "AspNetUsers",
                column: "GeslachtId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UniekNummer",
                table: "AspNetUsers",
                column: "UniekNummer",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InschrijvingWedstrijd_TrainerId",
                table: "InschrijvingWedstrijd",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_InschrijvingWedstrijd_WedstrijdReeksId",
                table: "InschrijvingWedstrijd",
                column: "WedstrijdReeksId");

            migrationBuilder.CreateIndex(
                name: "IX_InschrijvingWedstrijd_ZwemmerId",
                table: "InschrijvingWedstrijd",
                column: "ZwemmerId");

            migrationBuilder.CreateIndex(
                name: "IX_Mail_Naam",
                table: "Mail",
                column: "Naam",
                unique: true,
                filter: "[IsVerwijderd] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerGroep_TrainerId",
                table: "TrainerGroep",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerGroep_ZwemmerId",
                table: "TrainerGroep",
                column: "ZwemmerId");

            migrationBuilder.CreateIndex(
                name: "IX_VoogdZwemmer_VoogdId",
                table: "VoogdZwemmer",
                column: "VoogdId");

            migrationBuilder.CreateIndex(
                name: "IX_VoogdZwemmer_ZwemmerId",
                table: "VoogdZwemmer",
                column: "ZwemmerId");

            migrationBuilder.CreateIndex(
                name: "IX_Wedstrijd_PlaatsId",
                table: "Wedstrijd",
                column: "PlaatsId");

            migrationBuilder.CreateIndex(
                name: "IX_WedstrijdReeks_GeslachtId",
                table: "WedstrijdReeks",
                column: "GeslachtId");

            migrationBuilder.CreateIndex(
                name: "IX_WedstrijdReeks_ReeksTypeId",
                table: "WedstrijdReeks",
                column: "ReeksTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WedstrijdReeks_WedstrijdId",
                table: "WedstrijdReeks",
                column: "WedstrijdId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ContactBerichten");

            migrationBuilder.DropTable(
                name: "InschrijvingWedstrijd");

            migrationBuilder.DropTable(
                name: "Mail");

            migrationBuilder.DropTable(
                name: "Parameter");

            migrationBuilder.DropTable(
                name: "TrainerGroep");

            migrationBuilder.DropTable(
                name: "VerzondenMail");

            migrationBuilder.DropTable(
                name: "VoogdZwemmer");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "WedstrijdReeks");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ReeksType");

            migrationBuilder.DropTable(
                name: "Wedstrijd");

            migrationBuilder.DropTable(
                name: "Geslacht");

            migrationBuilder.DropTable(
                name: "Plaats");
        }
    }
}
