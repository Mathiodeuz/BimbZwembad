using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class AddWedstrijdTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Wedstrijd",
                columns: new[] { "Id", "Datum", "DeadlineInschrijven", "IsVerwijderd", "Naam", "PlaatsId", "UrlWedstrijd" },
                values: new object[] { 2, new DateOnly(2027, 1, 17), new DateTime(2027, 1, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), false, "Zwemclub wintermeeting", 1, null });

            migrationBuilder.InsertData(
                table: "WedstrijdReeks",
                columns: new[] { "Id", "GeslachtId", "IsVerwijderd", "MaxAantalInschrijvingen", "ReeksTypeId", "Startuur", "WedstrijdId" },
                values: new object[,]
                {
                    { 7, 1, false, 12, 1, "10:00", 2 },
                    { 8, 2, false, 12, 1, "10:30", 2 },
                    { 9, 2, false, 12, 2, "11:00", 2 }
                });

            migrationBuilder.InsertData(
                table: "InschrijvingWedstrijd",
                columns: new[] { "Id", "BehaaldePlaats", "BehaaldeTijd", "DatumAnnulatie", "DatumDefinitief", "DatumInschrijving", "IsVerwijderd", "RedenAnnulatie", "TrainerId", "WedstrijdReeksId", "ZwemmerId" },
                values: new object[,]
                {
                    { 13, null, null, null, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), false, null, "zwemclub-trainer-2", 7, "zwemclub-zwemmer-2" },
                    { 14, null, null, null, new DateTime(2026, 12, 2, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), false, null, "zwemclub-trainer-2", 8, "zwemclub-zwemmer-3" },
                    { 15, null, null, new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), false, "Kan wegens omstandigheden niet deelnemen.", "zwemclub-trainer-2", 9, "zwemclub-zwemmer-6" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InschrijvingWedstrijd",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "InschrijvingWedstrijd",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "InschrijvingWedstrijd",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Wedstrijd",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
