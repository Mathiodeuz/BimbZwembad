using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class AddWedstrijdInschrijvingMailTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[,]
                {
                    { 3, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>Je trainer heeft je ingeschreven voor een wedstrijd!\r\nHieronder vind je alle informatie over je inschrijving.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n\r\n<p>Let op: je inschrijving is voorlopig en is nog niet definitief\r\nbevestigd door je trainer.</p>\r\n\r\n<p>Zodra je inschrijving definitief bevestigd is, ontvang je\r\nhiervan een nieuwe e-mail.</p>\r\n\r\n<p>Veel succes met de voorbereidingen!</p>\r\n\r\n<p>Sportieve groeten,<br/>\r\nHet Zwemclub-team</p>", true, false, "InschrijvingWedstrijd", "Je bent ingeschreven voor een wedstrijd!" },
                    { 4, "<p>Beste {{Voornaam}},</p>\r\n\r\n<p>Goed nieuws! Je inschrijving voor onderstaande wedstrijd\r\nis definitief bevestigd door je trainer.</p>\r\n\r\n<p>Hieronder vind je alle informatie over de wedstrijd.</p>\r\n\r\n<p>\r\n    <strong>Wedstrijd:</strong> {{WedstrijdNaam}}<br/>\r\n    <strong>Reeks:</strong> {{ReeksNaam}}<br/>\r\n    <strong>Datum:</strong> {{DatumWedstrijd}}<br/>\r\n    <strong>Startuur:</strong> {{Startuur}}<br/>\r\n    <strong>Locatie:</strong> {{Locatie}}\r\n</p>\r\n\r\n<p>Je deelname is hiermee officieel bevestigd.</p>\r\n\r\n<p>Zorg ervoor dat je tijdig aanwezig bent en voldoende\r\nvoorbereid aan de start verschijnt.</p>\r\n\r\n<p>Veel succes en zwem ze!</p>\r\n\r\n<p>Sportieve groeten,<br/>\r\nHet Zwemclub-team</p>", true, false, "InschrijvingWedstrijdDefinitief", "Je wedstrijdinschrijving is definitief bevestigd!" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
