using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSAB_LIA_API.Migrations
{
    /// <inheritdoc />
    public partial class produktFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produkts_Warehouses_WarehouseId",
                table: "Produkts");

            migrationBuilder.DropIndex(
                name: "IX_Produkts_WarehouseId",
                table: "Produkts");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "Produkts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "Produkts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_WarehouseId",
                table: "Produkts",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produkts_Warehouses_WarehouseId",
                table: "Produkts",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
