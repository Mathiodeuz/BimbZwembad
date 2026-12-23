using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zwemclub.Migrations
{
    /// <inheritdoc />
    public partial class fixedspacing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 26,
                column: "Body",
                value: "<p>Beste trainer,</p>\r\n\r\n<p>\r\n    Hierbij ontvangt u het wekelijkse overzicht van de kinderen\r\n    en zwemmers die momenteel nog niet aan een trainer gekoppeld zijn.\r\n</p>\r\n\r\n<p>\r\n    Op dit moment zijn er <strong>{{AantalZwemmers}}</strong>\r\n    kinderen en zwemmers zonder toegewezen trainer.\r\n</p>\r\n\r\n<p><strong>Overzicht:</strong></p>\r\n\r\n<pre style=\"font-family: Arial, sans-serif; white-space: pre-wrap;\">{{ZwemmersLijst}</pre>\r\n\r\n<p>\r\n    We vragen u om dit overzicht na te kijken en waar nodig\r\n    rekening te houden met deze kinderen en zwemmers bij de\r\n    verdeling over de trainersgroepen.\r\n</p>\r\n\r\n<p>\r\n    Dit overzicht wordt automatisch wekelijks verstuurd\r\n    ter ondersteuning van de trainerswerking.\r\n</p>\r\n\r\n<p>\r\n    Sportieve groeten,<br/>\r\n    Het Zwemclub-team\r\n</p>");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Mail",
                keyColumn: "Id",
                keyValue: 26,
                column: "Body",
                value: "<p>Beste trainer,</p>\r\n\r\n<p>\r\n    Hierbij ontvangt u het wekelijkse overzicht van de kinderen\r\n    en zwemmers die momenteel nog niet aan een trainer gekoppeld zijn.\r\n</p>\r\n\r\n<p>\r\n    Op dit moment zijn er <strong>{{AantalZwemmers}}</strong>\r\n    kinderen en zwemmers zonder toegewezen trainer.\r\n</p>\r\n\r\n<p><strong>Overzicht:</strong></p>\r\n\r\n<pre style=\"font-family: Arial, sans-serif; white-space: pre-wrap;\">\r\n    {{ZwemmersLijst}}\r\n</pre>\r\n\r\n<p>\r\n    We vragen u om dit overzicht na te kijken en waar nodig\r\n    rekening te houden met deze kinderen en zwemmers bij de\r\n    verdeling over de trainersgroepen.\r\n</p>\r\n\r\n<p>\r\n    Dit overzicht wordt automatisch wekelijks verstuurd\r\n    ter ondersteuning van de trainerswerking.\r\n</p>\r\n\r\n<p>\r\n    Sportieve groeten,<br/>\r\n    Het Zwemclub-team\r\n</p>");
        }
    }
}
