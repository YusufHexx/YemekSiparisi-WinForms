using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YemekSiparis.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderDiscount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IndirimAciklama",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IndirimTutari",
                table: "Orders",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IndirimAciklama",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IndirimTutari",
                table: "Orders");
        }
    }
}
