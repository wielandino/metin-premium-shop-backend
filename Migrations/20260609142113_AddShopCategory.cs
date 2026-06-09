using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace metin_premium_shop_backend.Migrations
{
    /// <inheritdoc />
    public partial class AddShopCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShopCategoryId",
                table: "Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ShopCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameDe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentCategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopCategory_ShopCategory_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "ShopCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_ShopCategoryId",
                table: "Items",
                column: "ShopCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopCategory_ParentCategoryId",
                table: "ShopCategory",
                column: "ParentCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_ShopCategory_ShopCategoryId",
                table: "Items",
                column: "ShopCategoryId",
                principalTable: "ShopCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_ShopCategory_ShopCategoryId",
                table: "Items");

            migrationBuilder.DropTable(
                name: "ShopCategory");

            migrationBuilder.DropIndex(
                name: "IX_Items_ShopCategoryId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ShopCategoryId",
                table: "Items");
        }
    }
}
