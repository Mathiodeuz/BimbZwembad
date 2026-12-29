using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class CanUsePictures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanUsePictures",
                table: "AspNetUsers",
                type: "bit",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-2",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-3",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-4",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-5",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-6",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-ouder-7",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-2",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-3",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-4",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-trainer-5",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-voorzitter",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-10",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-11",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-12",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-13",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-14",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-15",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-16",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-17",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-18",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-19",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-2",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-3",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-4",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-5",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-6",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-7",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-8",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "zwemclub-zwemmer-9",
                column: "CanUsePictures",
                value: null);

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 18,
                column: "Body",
                value: "<p>Beste {{OuderNaam}},</p>\r\n<p>{{KindNaam}} met unieke nummer:{{UniekNummer}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account. Het account zal ingesteld worden als een zwemmer account.\r\nDit wil zeggen dat u geen controle meer heeft over het account. U kan nog wel uw kind zijn wedstrijden bekijken, gewoon niet annuleren.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanUsePictures",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 18,
                column: "Body",
                value: "<p>Beste {{OuderNaam}},</p>\r\n<p>{{KindNaam}} is 16 jaar geworden. Gelieve een eigen e-mailadres\r\nen eventueel een gsm-nummer te koppelen aan het account. Het account zal ingesteld worden als een zwemmer account.\r\nDit wil zeggen dat u geen controle meer heeft over het account. U kan nog wel uw kind zijn wedstrijden bekijken, gewoon niet annuleren.</p>\r\n<p>Sportieve groeten,<br/>Het Zwemclub-team</p>");
        }
    }
}
