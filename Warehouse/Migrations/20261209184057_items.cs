using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarehouseProgram.Migrations
{
    /// <inheritdoc />
    public partial class items : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemId_FK",
                schema: "AllItems",
                table: "ElectronicItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemId_FK",
                schema: "AllItems",
                table: "ElectronicItems");
        }
    }
}
