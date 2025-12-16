using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSAB_LIA_API.Migrations
{
    /// <inheritdoc />
    public partial class ProduktHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProduktHistorys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProduktId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MoveFromeWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoveToWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProduktHistorys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProduktHistorys_WarehouseSlots_MoveFromeWarehouseSlotId",
                        column: x => x.MoveFromeWarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProduktHistorys_WarehouseSlots_MoveToWarehouseSlotId",
                        column: x => x.MoveToWarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProduktHistorys_MoveFromeWarehouseSlotId",
                table: "ProduktHistorys",
                column: "MoveFromeWarehouseSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_ProduktHistorys_MoveToWarehouseSlotId",
                table: "ProduktHistorys",
                column: "MoveToWarehouseSlotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProduktHistorys");
        }
    }
}
