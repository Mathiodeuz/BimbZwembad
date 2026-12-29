using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class WeeklyMail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KindLeeftijdMeldingen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KindUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OuderUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MijlpaalLeeftijd = table.Column<int>(type: "int", nullable: false),
                    VerzondenOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KindLeeftijdMeldingen", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 24,
                column: "Body",
                value: "<p>Beste,</p>\r\n\r\n<p>We willen u informeren dat de inschrijving van {{ZwemmerNaam}}\r\ngeannuleerd is.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Datum:</strong> {{WedstrijdDatum}}<br/>\r\n    <strong>Reeks:</strong> {{Reeks}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}<br/>\r\n    <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>\r\n    <strong>Reden:</strong> {{Reden}}\r\n</p>\r\n\r\n<p>Gelieve hiermee rekening te houden bij de verdere wedstrijdplanning.</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");

            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[] { 26, "<p>Beste trainer,</p>\r\n\r\n<p>\r\n    Hierbij ontvangt u het wekelijkse overzicht van de kinderen\r\n    en zwemmers die momenteel nog niet aan een trainer gekoppeld zijn.\r\n</p>\r\n\r\n<p>\r\n    Op dit moment zijn er <strong>{{AantalZwemmers}}</strong>\r\n    kinderen en zwemmers zonder toegewezen trainer.\r\n</p>\r\n\r\n<p><strong>Overzicht:</strong></p>\r\n\r\n<ul>\r\n    {{ZwemmersLijst}}\r\n</ul>\r\n\r\n<p>\r\n    We vragen u om dit overzicht na te kijken en waar nodig\r\n    rekening te houden met deze kinderen en zwemmers bij de\r\n    verdeling over de trainersgroepen.\r\n</p>\r\n\r\n<p>\r\n    Dit overzicht wordt automatisch wekelijks verstuurd\r\n    ter ondersteuning van de trainerswerking.\r\n</p>\r\n\r\n<p>\r\n    Sportieve groeten,<br/>\r\n    Het Zwemclub-team\r\n</p>", true, false, "NietGekoppeldeZwemmersWeekoverzicht", "Wekelijks overzicht - Kinderen en zwemmers zonder trainer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KindLeeftijdMeldingen");

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 24,
                column: "Body",
                value: "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>We willen u informeren dat de zwemmer {{ZwemmerNaam}}\r\nzijn/haar wedstrijdinschrijving heeft geannuleerd.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Datum:</strong> {{WedstrijdDatum}}<br/>\r\n    <strong>Reeks:</strong> {{Reeks}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}<br/>\r\n    <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>\r\n    <strong>Reden:</strong> {{Reden}}\r\n</p>\r\n\r\n<p>Gelieve hiermee rekening te houden bij de verdere wedstrijdplanning.</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");
        }
    }
}
