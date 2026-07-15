using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration11 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Insurance_Employees_CreatedById",
                table: "Insurance");

            migrationBuilder.DropForeignKey(
                name: "FK_Insurance_PaymentModes_PaymentModeId",
                table: "Insurance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Insurance",
                table: "Insurance");

            migrationBuilder.RenameTable(
                name: "Insurance",
                newName: "Insurances");

            migrationBuilder.RenameIndex(
                name: "IX_Insurance_PaymentModeId",
                table: "Insurances",
                newName: "IX_Insurances_PaymentModeId");

            migrationBuilder.RenameIndex(
                name: "IX_Insurance_CreatedById",
                table: "Insurances",
                newName: "IX_Insurances_CreatedById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Insurances",
                table: "Insurances",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Insurances_Employees_CreatedById",
                table: "Insurances",
                column: "CreatedById",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Insurances_PaymentModes_PaymentModeId",
                table: "Insurances",
                column: "PaymentModeId",
                principalTable: "PaymentModes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Insurances_Employees_CreatedById",
                table: "Insurances");

            migrationBuilder.DropForeignKey(
                name: "FK_Insurances_PaymentModes_PaymentModeId",
                table: "Insurances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Insurances",
                table: "Insurances");

            migrationBuilder.RenameTable(
                name: "Insurances",
                newName: "Insurance");

            migrationBuilder.RenameIndex(
                name: "IX_Insurances_PaymentModeId",
                table: "Insurance",
                newName: "IX_Insurance_PaymentModeId");

            migrationBuilder.RenameIndex(
                name: "IX_Insurances_CreatedById",
                table: "Insurance",
                newName: "IX_Insurance_CreatedById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Insurance",
                table: "Insurance",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Insurance_Employees_CreatedById",
                table: "Insurance",
                column: "CreatedById",
                principalTable: "Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Insurance_PaymentModes_PaymentModeId",
                table: "Insurance",
                column: "PaymentModeId",
                principalTable: "PaymentModes",
                principalColumn: "Id");
        }
    }
}
