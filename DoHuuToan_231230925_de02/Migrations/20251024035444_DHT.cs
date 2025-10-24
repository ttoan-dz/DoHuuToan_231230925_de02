using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DoHuuToan_231230925_de02.Migrations
{
    /// <inheritdoc />
    public partial class DHT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HvtCatalogs",
                columns: table => new
                {
                    hvtId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hvtCateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hvtCatePrice = table.Column<double>(type: "float", nullable: false),
                    hvtCateQty = table.Column<int>(type: "int", nullable: false),
                    hvtPicture = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hvtCateActive = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HvtCatalogs", x => x.hvtId);
                });

            migrationBuilder.InsertData(
                table: "HvtCatalogs",
                columns: new[] { "hvtId", "hvtCateActive", "hvtCateName", "hvtCatePrice", "hvtCateQty", "hvtPicture" },
                values: new object[,]
                {
                    { 1, "Active", "Laptop Acer Aspire", 15000000.0, 10, "acer.jpg" },
                    { 2, "Active", "Điện thoại Samsung Galaxy", 12000000.0, 5, "samsung.jpg" },
                    { 3, "Active", "Duong Van Hao Product", 9999999.0, 1, "hvt_hao.jpg" },
                    { 4, "Active", "Sản phẩm của Đỗ Hữu Toàn", 9999999.0, 1, "do_huu_toan.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HvtCatalogs");
        }
    }
}
