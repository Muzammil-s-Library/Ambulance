using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ambulance.Migrations
{
    /// <inheritdoc />
    public partial class addeddistance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "distancekm",
                table: "Assign",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "distancekm",
                table: "Assign");
        }
    }
}
