using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class newMails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[,]
                {
                    { 22, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>We willen u graag informeren dat uw kind door de trainer\r\nwerd ingeschreven voor een zwemwedstrijd.</p>\r\n\r\n<p>Hieronder vindt u de informatie over de voorlopige inschrijving:</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n\r\n<p>Let op: deze inschrijving is voorlopig en moet nog definitief\r\nbevestigd worden door de trainer.</p>\r\n\r\n<p>Zodra de inschrijving definitief bevestigd is, ontvangt u\r\nhiervan een nieuwe e-mail.</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "InschrijvingWedstrijdVoogd", "Uw kind is ingeschreven voor een wedstrijd" },
                    { 23, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>Goed nieuws! De inschrijving van uw kind voor onderstaande\r\nzwemwedstrijd werd definitief bevestigd door de trainer.</p>\r\n\r\n<p>Hieronder vindt u alle informatie over de wedstrijd:</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n\r\n<p>De deelname van uw kind is hiermee officieel bevestigd.</p>\r\n\r\n<p>Gelieve ervoor te zorgen dat uw kind tijdig aanwezig is.</p>\r\n\r\n<p>Veel succes!</p>\r\n\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "InschrijvingWedstrijdDefinitiefVoogd", "De wedstrijdinschrijving van uw kind is definitief bevestigd" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 23);
        }
    }
}
