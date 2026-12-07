using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class TrainerToInschrijvingWedstrijdModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrainerId",
                table: "InschrijvingWedstrijd",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            

            migrationBuilder.InsertData(
                table: "Mail",
                columns: new[] { "Id", "Body", "IsSjabloon", "IsVerwijderd", "Naam", "Onderwerp" },
                values: new object[] { 2, "<p>Beste {{Voornaam}},</p><p>Je account ({{UniekNummer}}) is ontkoppeld. Stel via deze link je wachtwoord in: <a href=\"{{WachtwoordLink}}\">Wachtwoord instellen</a></p>", true, false, "WachtwoordInstellenZwemmer", "Stel je wachtwoord in voor Zwemclub" });

            migrationBuilder.CreateIndex(
                name: "IX_InschrijvingWedstrijd_TrainerId",
                table: "InschrijvingWedstrijd",
                column: "TrainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InschrijvingWedstrijd_AspNetUsers_TrainerId",
                table: "InschrijvingWedstrijd",
                column: "TrainerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InschrijvingWedstrijd_AspNetUsers_TrainerId",
                table: "InschrijvingWedstrijd");

            migrationBuilder.DropIndex(
                name: "IX_InschrijvingWedstrijd_TrainerId",
                table: "InschrijvingWedstrijd");

            migrationBuilder.DeleteData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "TrainerId",
                table: "InschrijvingWedstrijd");
        }
    }
}
