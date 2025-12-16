using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSAB_LIA_API.Migrations
{
    /// <inheritdoc />
    public partial class AddProductHistoryAndAuditLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistorys_WarehouseSlots_MoveFromeWarehouseSlotId",
                table: "ProductHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistorys_WarehouseSlots_MoveToWarehouseSlotId",
                table: "ProductHistorys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductHistorys",
                table: "ProductHistorys");

            migrationBuilder.DropColumn(
                name: "MoveDate",
                table: "ProductHistorys");

            migrationBuilder.RenameTable(
                name: "ProductHistorys",
                newName: "ProductHistories");

            migrationBuilder.RenameColumn(
                name: "MoveFromeWarehouseSlotId",
                table: "ProductHistories",
                newName: "MoveFromWarehouseSlotId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductHistorys_MoveToWarehouseSlotId",
                table: "ProductHistories",
                newName: "IX_ProductHistories_MoveToWarehouseSlotId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductHistorys_MoveFromeWarehouseSlotId",
                table: "ProductHistories",
                newName: "IX_ProductHistories_MoveFromWarehouseSlotId");

            migrationBuilder.AlterColumn<Guid>(
                name: "MoveToWarehouseSlotId",
                table: "ProductHistories",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Action",
                table: "ProductHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "HappenedAt",
                table: "ProductHistories",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ProductHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductHistories",
                table: "ProductHistories",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HappenedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductHistories_ProductId",
                table: "ProductHistories",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistories_Products_ProductId",
                table: "ProductHistories",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistories_WarehouseSlots_MoveFromWarehouseSlotId",
                table: "ProductHistories",
                column: "MoveFromWarehouseSlotId",
                principalTable: "WarehouseSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistories_WarehouseSlots_MoveToWarehouseSlotId",
                table: "ProductHistories",
                column: "MoveToWarehouseSlotId",
                principalTable: "WarehouseSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistories_Products_ProductId",
                table: "ProductHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistories_WarehouseSlots_MoveFromWarehouseSlotId",
                table: "ProductHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductHistories_WarehouseSlots_MoveToWarehouseSlotId",
                table: "ProductHistories");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductHistories",
                table: "ProductHistories");

            migrationBuilder.DropIndex(
                name: "IX_ProductHistories_ProductId",
                table: "ProductHistories");

            migrationBuilder.DropColumn(
                name: "Action",
                table: "ProductHistories");

            migrationBuilder.DropColumn(
                name: "HappenedAt",
                table: "ProductHistories");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "ProductHistories");

            migrationBuilder.RenameTable(
                name: "ProductHistories",
                newName: "ProductHistorys");

            migrationBuilder.RenameColumn(
                name: "MoveFromWarehouseSlotId",
                table: "ProductHistorys",
                newName: "MoveFromeWarehouseSlotId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductHistories_MoveToWarehouseSlotId",
                table: "ProductHistorys",
                newName: "IX_ProductHistorys_MoveToWarehouseSlotId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductHistories_MoveFromWarehouseSlotId",
                table: "ProductHistorys",
                newName: "IX_ProductHistorys_MoveFromeWarehouseSlotId");

            migrationBuilder.AlterColumn<Guid>(
                name: "MoveToWarehouseSlotId",
                table: "ProductHistorys",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MoveDate",
                table: "ProductHistorys",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductHistorys",
                table: "ProductHistorys",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistorys_WarehouseSlots_MoveFromeWarehouseSlotId",
                table: "ProductHistorys",
                column: "MoveFromeWarehouseSlotId",
                principalTable: "WarehouseSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductHistorys_WarehouseSlots_MoveToWarehouseSlotId",
                table: "ProductHistorys",
                column: "MoveToWarehouseSlotId",
                principalTable: "WarehouseSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
