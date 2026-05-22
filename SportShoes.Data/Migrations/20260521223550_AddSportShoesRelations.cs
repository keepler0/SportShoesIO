using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportShoes.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSportShoesRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SportShoes_Sizes_SizeId",
                table: "SportShoes");

            migrationBuilder.DropIndex(
                name: "IX_SportShoes_SizeId",
                table: "SportShoes");

            migrationBuilder.AddForeignKey(
                name: "FK_SportShoes_Sizes_SportId",
                table: "SportShoes",
                column: "SportId",
                principalTable: "Sizes",
                principalColumn: "SizeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SportShoes_Sizes_SportId",
                table: "SportShoes");

            migrationBuilder.CreateIndex(
                name: "IX_SportShoes_SizeId",
                table: "SportShoes",
                column: "SizeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SportShoes_Sizes_SizeId",
                table: "SportShoes",
                column: "SizeId",
                principalTable: "Sizes",
                principalColumn: "SizeId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
