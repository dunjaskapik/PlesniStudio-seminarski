using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlesniStudioDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxBrojClanovaToGrupa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clanarine_Grupa_GrupaId",
                table: "Clanarine");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupa_AspNetUsers_TrenerId",
                table: "Grupa");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupa_PlesniStilovi_PlesniStilId",
                table: "Grupa");

            migrationBuilder.DropForeignKey(
                name: "FK_Treninzi_Grupa_GrupaId",
                table: "Treninzi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Grupa",
                table: "Grupa");

            migrationBuilder.RenameTable(
                name: "Grupa",
                newName: "Grupe");

            migrationBuilder.RenameIndex(
                name: "IX_Grupa_TrenerId",
                table: "Grupe",
                newName: "IX_Grupe_TrenerId");

            migrationBuilder.RenameIndex(
                name: "IX_Grupa_PlesniStilId",
                table: "Grupe",
                newName: "IX_Grupe_PlesniStilId");

            migrationBuilder.AddColumn<int>(
                name: "MaxBrojClanova",
                table: "Treninzi",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Grupe",
                table: "Grupe",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clanarine_Grupe_GrupaId",
                table: "Clanarine",
                column: "GrupaId",
                principalTable: "Grupe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupe_AspNetUsers_TrenerId",
                table: "Grupe",
                column: "TrenerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupe_PlesniStilovi_PlesniStilId",
                table: "Grupe",
                column: "PlesniStilId",
                principalTable: "PlesniStilovi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Treninzi_Grupe_GrupaId",
                table: "Treninzi",
                column: "GrupaId",
                principalTable: "Grupe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clanarine_Grupe_GrupaId",
                table: "Clanarine");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupe_AspNetUsers_TrenerId",
                table: "Grupe");

            migrationBuilder.DropForeignKey(
                name: "FK_Grupe_PlesniStilovi_PlesniStilId",
                table: "Grupe");

            migrationBuilder.DropForeignKey(
                name: "FK_Treninzi_Grupe_GrupaId",
                table: "Treninzi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Grupe",
                table: "Grupe");

            migrationBuilder.DropColumn(
                name: "MaxBrojClanova",
                table: "Treninzi");

            migrationBuilder.RenameTable(
                name: "Grupe",
                newName: "Grupa");

            migrationBuilder.RenameIndex(
                name: "IX_Grupe_TrenerId",
                table: "Grupa",
                newName: "IX_Grupa_TrenerId");

            migrationBuilder.RenameIndex(
                name: "IX_Grupe_PlesniStilId",
                table: "Grupa",
                newName: "IX_Grupa_PlesniStilId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Grupa",
                table: "Grupa",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clanarine_Grupa_GrupaId",
                table: "Clanarine",
                column: "GrupaId",
                principalTable: "Grupa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupa_AspNetUsers_TrenerId",
                table: "Grupa",
                column: "TrenerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Grupa_PlesniStilovi_PlesniStilId",
                table: "Grupa",
                column: "PlesniStilId",
                principalTable: "PlesniStilovi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Treninzi_Grupa_GrupaId",
                table: "Treninzi",
                column: "GrupaId",
                principalTable: "Grupa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
