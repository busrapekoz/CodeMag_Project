using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeMag_Project.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSSCCColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SerialNumbers_SSCC",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "SSCC",
                table: "SerialNumbers");

            migrationBuilder.AddColumn<string>(
                name: "CaseSSCC",
                table: "SerialNumbers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PalletSSCC",
                table: "SerialNumbers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_SerialNumbers_CaseSSCC",
                table: "SerialNumbers",
                column: "CaseSSCC");

            migrationBuilder.CreateIndex(
                name: "IX_SerialNumbers_PalletSSCC",
                table: "SerialNumbers",
                column: "PalletSSCC");

            migrationBuilder.AddForeignKey(
                name: "FK_SerialNumbers_WorkOrders_WorkOrderId",
                table: "SerialNumbers",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SerialNumbers_WorkOrders_WorkOrderId",
                table: "SerialNumbers");

            migrationBuilder.DropIndex(
                name: "IX_SerialNumbers_CaseSSCC",
                table: "SerialNumbers");

            migrationBuilder.DropIndex(
                name: "IX_SerialNumbers_PalletSSCC",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "CaseSSCC",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "PalletSSCC",
                table: "SerialNumbers");

            migrationBuilder.AddColumn<string>(
                name: "SSCC",
                table: "SerialNumbers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SerialNumbers_SSCC",
                table: "SerialNumbers",
                column: "SSCC",
                unique: true,
                filter: "[SSCC] IS NOT NULL");
        }
    }
}
