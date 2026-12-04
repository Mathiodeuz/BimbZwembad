using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class TrainerUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "DatumTot",
                table: "TrainerGroep",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FederatieNummer", "Geboortedatum", "GeslachtId", "IsActief", "IsVerwijderd", "LockoutEnabled", "LockoutEnd", "Naam", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfielFoto", "SecurityStamp", "TwoFactorEnabled", "UniekNummer", "UserName", "Voornaam" },
                values: new object[,]
                {
                    { "zwemclub-trainer-4", 0, "trainer-4-concurrency-v1", "trainer-4@zwemclub.example", false, null, new DateOnly(1992, 4, 12), 2, true, false, false, null, "Peeters", "TRAINER-4@ZWEMCLUB.EXAMPLE", "TRAINER-4@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-4-security-v1", false, "ZC-0015", "trainer-4@zwemclub.example", "Sarah" },
                    { "zwemclub-trainer-5", 0, "trainer-5-concurrency-v1", "trainer-5@zwemclub.example", false, null, new DateOnly(1987, 8, 21), 1, true, false, false, null, "Dubois", "TRAINER-5@ZWEMCLUB.EXAMPLE", "TRAINER-5@ZWEMCLUB.EXAMPLE", null, null, false, null, "trainer-5-security-v1", false, "ZC-0016", "trainer-5@zwemclub.example", "Thomas" },
                    { "zwemclub-zwemmer-10", 0, "zwemmer-10-concurrency-v1", "zwemmer-10@zwemclub.example", false, "VZF-0020", new DateOnly(2013, 3, 17), 2, true, false, false, null, "Maes", "ZWEMMER-10@ZWEMCLUB.EXAMPLE", "ZWEMMER-10@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-10-security-v1", false, "ZC-0020", "zwemmer-10@zwemclub.example", "Ella" },
                    { "zwemclub-zwemmer-11", 0, "zwemmer-11-concurrency-v1", "zwemmer-11@zwemclub.example", false, "VZF-0021", new DateOnly(2012, 12, 6), 1, true, false, false, null, "Claes", "ZWEMMER-11@ZWEMCLUB.EXAMPLE", "ZWEMMER-11@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-11-security-v1", false, "ZC-0021", "zwemmer-11@zwemclub.example", "Finn" },
                    { "zwemclub-zwemmer-7", 0, "zwemmer-7-concurrency-v1", "zwemmer-7@zwemclub.example", false, "VZF-0017", new DateOnly(2013, 5, 14), 1, true, false, false, null, "Peeters", "ZWEMMER-7@ZWEMCLUB.EXAMPLE", "ZWEMMER-7@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-7-security-v1", false, "ZC-0017", "zwemmer-7@zwemclub.example", "Liam" },
                    { "zwemclub-zwemmer-8", 0, "zwemmer-8-concurrency-v1", "zwemmer-8@zwemclub.example", false, "VZF-0018", new DateOnly(2014, 1, 9), 2, true, false, false, null, "Willems", "ZWEMMER-8@ZWEMCLUB.EXAMPLE", "ZWEMMER-8@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-8-security-v1", false, "ZC-0018", "zwemmer-8@zwemclub.example", "Noor" },
                    { "zwemclub-zwemmer-9", 0, "zwemmer-9-concurrency-v1", "zwemmer-9@zwemclub.example", false, "VZF-0019", new DateOnly(2012, 10, 3), 1, false, false, false, null, "Jacobs", "ZWEMMER-9@ZWEMCLUB.EXAMPLE", "ZWEMMER-9@ZWEMCLUB.EXAMPLE", null, null, false, null, "zwemmer-9-security-v1", false, "ZC-0019", "zwemmer-9@zwemclub.example", "Mats" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-4");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-5");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-10");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-11");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-7");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-8");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-9");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DatumTot",
                table: "TrainerGroep",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);
        }
    }
}
