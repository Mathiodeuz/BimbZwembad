using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class CancelationMails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[,]
                {
                    { 24, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>We willen u informeren dat de zwemmer {{ZwemmerNaam}}\r\nzijn/haar wedstrijdinschrijving heeft geannuleerd.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Datum:</strong> {{WedstrijdDatum}}<br/>\r\n    <strong>Reeks:</strong> {{Reeks}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}<br/>\r\n    <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>\r\n    <strong>Reden:</strong> {{Reden}}\r\n</p>\r\n\r\n<p>Gelieve hiermee rekening te houden bij de verdere wedstrijdplanning.</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "AnnuleringWedstrijdTrainer", "Een zwemmer heeft een wedstrijdinschrijving geannuleerd" },
                    { 25, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>We willen u informeren dat uw kind {{ZwemmerNaam}}\r\nde volgende wedstrijdinschrijving heeft geannuleerd.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Datum:</strong> {{WedstrijdDatum}}<br/>\r\n    <strong>Reeks:</strong> {{Reeks}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}<br/>\r\n    <strong>Annuleringsdatum:</strong> {{AnnuleringDatum}}<br/>\r\n    <strong>Reden:</strong> {{Reden}}\r\n</p>\r\n\r\n<p>De trainer werd eveneens op de hoogte gebracht van deze annulering.</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "AnnuleringWedstrijdVoogd", "Uw kind heeft een wedstrijdinschrijving geannuleerd" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 25);
        }
    }
}
