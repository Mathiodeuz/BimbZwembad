using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class MailNaamUniekeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSjabloon",
                table: "Mail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsSjabloon",
                value: false);

            migrationBuilder.CreateIndex(
                name: "IX_Mail_Naam",
                table: "Mail",
                column: "Naam",
                unique: true,
                filter: "[IsVerwijderd] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Mail_Naam",
                table: "Mail");

            migrationBuilder.DropColumn(
                name: "IsSjabloon",
                table: "Mail");
        }
    }
}
