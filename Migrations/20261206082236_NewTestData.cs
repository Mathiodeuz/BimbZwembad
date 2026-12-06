using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class NewTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 9,
                column: "GeslachtId",
                value: 3);

            migrationBuilder.InsertData(
                table: "WedstrijdReeks",
                columns: new[] { "Id", "GeslachtId", "IsVerwijderd", "MaxAantalInschrijvingen", "ReeksTypeId", "Startuur", "WedstrijdId" },
                values: new object[] { 10, 1, false, 16, 2, "11:00", 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "WedstrijdReeks",
                keyColumn: "Id",
                keyValue: 9,
                column: "GeslachtId",
                value: 2);
        }
    }
}
