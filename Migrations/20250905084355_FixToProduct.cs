using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSAB_LIA_API.Migrations
{
    /// <inheritdoc />
    public partial class FixToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProduktHistorys");

            migrationBuilder.DropTable(
                name: "Produkts");

            migrationBuilder.DropTable(
                name: "ProduktTypes");

            migrationBuilder.CreateTable(
                name: "ProductHistorys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MoveFromeWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoveToWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductHistorys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductHistorys_WarehouseSlots_MoveFromeWarehouseSlotId",
                        column: x => x.MoveFromeWarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductHistorys_WarehouseSlots_MoveToWarehouseSlotId",
                        column: x => x.MoveToWarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateArrived = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_ProductTypes_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_WarehouseSlots_WarehouseSlotId",
                        column: x => x.WarehouseSlotId,
                        principalTable: "WarehouseSlots",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistorys_MoveFromeWarehouseSlotId",
                table: "ProductHistorys",
                column: "MoveFromeWarehouseSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistorys_MoveToWarehouseSlotId",
                table: "ProductHistorys",
                column: "MoveToWarehouseSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductTypeId",
                table: "Products",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_WarehouseSlotId",
                table: "Products",
                column: "WarehouseSlotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductHistorys");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ProductTypes");

            migrationBuilder.CreateTable(
                name: "ProduktHistorys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoveFromeWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoveToWarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProduktId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "ProduktTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProduktTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produkts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProduktTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseSlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DateArrived = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProduktHistorys_MoveFromeWarehouseSlotId",
                table: "ProduktHistorys",
                column: "MoveFromeWarehouseSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_ProduktHistorys_MoveToWarehouseSlotId",
                table: "ProduktHistorys",
                column: "MoveToWarehouseSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_ProduktTypeId",
                table: "Produkts",
                column: "ProduktTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Produkts_WarehouseSlotId",
                table: "Produkts",
                column: "WarehouseSlotId");
        }
    }
}
