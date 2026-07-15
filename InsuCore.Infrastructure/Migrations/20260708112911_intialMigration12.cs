using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration12 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "Insurances");

            migrationBuilder.AddColumn<string>(
                name: "ShortName",
                table: "InsuranceTypes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "InsuranceTypeId",
                table: "Insurances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Insurances_InsuranceTypeId",
                table: "Insurances",
                column: "InsuranceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Insurances_InsuranceTypes_InsuranceTypeId",
                table: "Insurances",
                column: "InsuranceTypeId",
                principalTable: "InsuranceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Insurances_InsuranceTypes_InsuranceTypeId",
                table: "Insurances");

            migrationBuilder.DropIndex(
                name: "IX_Insurances_InsuranceTypeId",
                table: "Insurances");

            migrationBuilder.DropColumn(
                name: "ShortName",
                table: "InsuranceTypes");

            migrationBuilder.DropColumn(
                name: "InsuranceTypeId",
                table: "Insurances");

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "Insurances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
