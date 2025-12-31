using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace REALTOR_E_PROJECT.Migrations
{
    /// <inheritdoc />
    public partial class sellertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryListingId",
                table: "privateSellers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_privateSellers_CategoryListingId",
                table: "privateSellers",
                column: "CategoryListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_privateSellers_CategoryListings_CategoryListingId",
                table: "privateSellers",
                column: "CategoryListingId",
                principalTable: "CategoryListings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_privateSellers_CategoryListings_CategoryListingId",
                table: "privateSellers");

            migrationBuilder.DropIndex(
                name: "IX_privateSellers_CategoryListingId",
                table: "privateSellers");

            migrationBuilder.DropColumn(
                name: "CategoryListingId",
                table: "privateSellers");
        }
    }
}
