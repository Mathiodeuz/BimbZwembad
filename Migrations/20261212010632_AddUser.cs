using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class AddUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FederatieNummer", "Geboortedatum", "GeslachtId", "IsActief", "IsVerwijderd", "LockoutEnabled", "LockoutEnd", "Naam", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfielFoto", "SecurityStamp", "TwoFactorEnabled", "UniekNummer", "UserName", "Voornaam" },
                values: new object[] { "zwemclub-zwemmer-19", 0, "zwemmer-19-concurrency-v1", "zwemmer19@test.be", true, null, new DateOnly(2012, 4, 12), 1, true, false, false, null, "Springers", "ZWEMMER19@TEST.BE", "ZWEMCLUB-ZWEMMER-19", null, null, false, null, "zwemmer-19-security-v1", false, "ZC-0032", "zwemclub-zwemmer-19", "Matske" });

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 21,
                column: "Body",
                value: "<p>Beste,</p>\r\n\r\n<p>We willen je graag informeren over een aankomende zwemwedstrijd waaraan je kunt deelnemen!</p>\r\n\r\n<p><strong>Wedstrijdgegevens</strong></p>\r\n\r\n<ul>\r\n<li><strong>Wedstrijd:</strong> {{Wedstrijd}}</li>\r\n<li><strong>Datum:</strong> {{WedstrijdDatum}}</li>\r\n<li><strong>Locatie:</strong> {{Locatie}}</li>\r\n<li><strong>Adres:</strong> {{Adres}}</li>\r\n</ul>\r\n\r\n<p><strong>Inschrijven</strong></p>\r\n\r\n<p>Wil je deelnemen aan deze wedstrijd? Bespreek je deelname met je trainer, zodat je tijdig ingeschreven kunt worden.</p>\r\n\r\n<p>De deadline voor inschrijvingen is <strong>{{DeadlineInschrijven}}</strong>. Zorg ervoor dat je tijdig laat weten of je wilt deelnemen.</p>\r\n\r\n<p>Meer informatie over de wedstrijd vind je via onderstaande link:</p>\r\n\r\n<p><a href=\"{{WedstrijdUrl}}\">Bekijk de wedstrijdinformatie</a></p>\r\n\r\n<p>We hopen je te mogen verwelkomen op deze wedstrijd en wensen je alvast veel succes!</p>\r\n\r\n<p>Sportieve groeten,<br>\r\nHet Zwemclub-team</p>");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-19");

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 21,
                column: "Body",
                value: "<p>Beste {{Naam}},</p>\r\n<p>De wedstrijd {{Wedstrijd}} is zo juist aangemaakt.</p>\r\n<p>Gelieve nog enkele uren te wachten zodat er wedstrijdreeksen kunnen aangemaakt worden.</p>\r\n<p>Hierna kan u zwemmers inschrijven voor de wedstrijd.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");
        }
    }
}
