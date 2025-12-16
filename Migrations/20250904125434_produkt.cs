using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSAB_LIA_API.Migrations
{
    /// <inheritdoc />
    public partial class produkt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Produkts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateArrived = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProduktTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produkts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produkts_ProduktTypes_ProduktTypeId",
                        column: x => x.ProduktTypeId,
                        principalTable: "ProduktTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Produkts_WarehouseSlots_WarehouseSlotId",
                        column: x => x.WarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Produkts_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_ProduktTypeId",
                table: "Produkts",
                column: "ProduktTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_WarehouseId",
                table: "Produkts",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_WarehouseSlotId",
                table: "Produkts",
                column: "WarehouseSlotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Produkts");
        }
    }
}
