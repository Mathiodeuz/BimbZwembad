using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class AddMailQueue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.CreateTable(
                name: "EmailQueue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ontvanger = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Onderwerp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SjabloonNaam = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AangemaaktOp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LaatstePoging = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VolgendePoging = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AantalPogingen = table.Column<int>(type: "int", nullable: false),
                    LaatsteFoutmelding = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVerzonden = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailQueue", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 18,
                column: "Body",
                value: "<p>Beste {{OuderNaam}},</p>\r\n<p>{{KindNaam}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account. Het account zal ingesteld worden als een zwemmer account.\r\nDit wil zeggen dat u geen controle meer heeft over het account. U kan nog wel uw kind zijn wedstrijden bekijken, gewoon niet annuleren.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");

            migrationBuilder.CreateIndex(
                name: "IX_EmailQueue_IsVerzonden_VolgendePoging",
                table: "EmailQueue",
                columns: new[] { "IsVerzonden", "VolgendePoging" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailQueue");

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 18,
                column: "Body",
                value: "<p>Beste {{OuderNaam}},</p>\r\n<p>{{KindNaam}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");

            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[] { 19, "<p>Beste {{Naam}},</p>\r\n<p>De wedstrijd {{Wedstrijd}} heeft u geannuleerd met reden {{AnnulatieReden}}.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>", true, false, "AnnuleringWedstrijd", "Annulering wedstrijd: {{Wedstrijd}}" });
        }
    }
}
