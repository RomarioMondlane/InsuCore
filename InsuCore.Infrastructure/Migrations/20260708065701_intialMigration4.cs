using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientIdentityDocuments_MaritalStatus_MaritalStatusId",
                table: "ClientIdentityDocuments");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientIdentityDocuments_MaritalStatus_MaritalStatusId",
                table: "ClientIdentityDocuments",
                column: "MaritalStatusId",
                principalTable: "MaritalStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientIdentityDocuments_MaritalStatus_MaritalStatusId",
                table: "ClientIdentityDocuments");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientIdentityDocuments_MaritalStatus_MaritalStatusId",
                table: "ClientIdentityDocuments",
                column: "MaritalStatusId",
                principalTable: "MaritalStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
