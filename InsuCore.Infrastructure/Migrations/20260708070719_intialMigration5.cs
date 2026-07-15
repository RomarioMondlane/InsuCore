using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuCore.Infrastructure.Migrations
{
    public partial class intialMigration5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_ClientSegment_ClientSegmentId",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientSegment",
                table: "ClientSegment");

            migrationBuilder.RenameTable(
                name: "ClientSegment",
                newName: "ClientSegments");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientSegments",
                table: "ClientSegments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_ClientSegments_ClientSegmentId",
                table: "Clients",
                column: "ClientSegmentId",
                principalTable: "ClientSegments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_ClientSegments_ClientSegmentId",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientSegments",
                table: "ClientSegments");

            migrationBuilder.RenameTable(
                name: "ClientSegments",
                newName: "ClientSegment");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientSegment",
                table: "ClientSegment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_ClientSegment_ClientSegmentId",
                table: "Clients",
                column: "ClientSegmentId",
                principalTable: "ClientSegment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
