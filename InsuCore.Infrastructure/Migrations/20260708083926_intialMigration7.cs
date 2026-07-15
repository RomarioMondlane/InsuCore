using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Employees_EmployeeId",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Clients_EmployeeId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "Clients");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_EmployeeId",
                table: "Clients",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Employees_EmployeeId",
                table: "Clients",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
