using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientIdentityDocuments_ClientId",
                table: "ClientIdentityDocuments");

            migrationBuilder.CreateIndex(
                name: "IX_ClientIdentityDocuments_ClientId",
                table: "ClientIdentityDocuments",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientIdentityDocuments_Number",
                table: "ClientIdentityDocuments",
                column: "Number");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientIdentityDocuments_ClientId",
                table: "ClientIdentityDocuments");

            migrationBuilder.DropIndex(
                name: "IX_ClientIdentityDocuments_Number",
                table: "ClientIdentityDocuments");

            migrationBuilder.CreateIndex(
                name: "IX_ClientIdentityDocuments_ClientId",
                table: "ClientIdentityDocuments",
                column: "ClientId");
        }
    }
}
