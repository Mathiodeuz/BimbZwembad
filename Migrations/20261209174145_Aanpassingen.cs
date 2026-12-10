using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class Aanpassingen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[] { 5, "<p>Beste {{OuderNaam}},</p>\r\n\r\n<p>{{KindNaam}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account.</p>\r\n\r\n<p>Sportieve groeten,<br/>\r\nHet Zwemclub-team</p>", true, false, "KindZestienJaar", "{{KindNaam}} is 16 jaar geworden" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_FederatieNummer",
                table: "AspNetUsers",
                column: "FederatieNummer",
                unique: true,
                filter: "[FederatieNummer] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_FederatieNummer",
                table: "AspNetUsers");

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
