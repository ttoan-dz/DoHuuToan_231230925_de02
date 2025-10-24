using Microsoft.EntityFrameworkCore;

namespace DoHuuToan_231230925_de02.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<DHTCatalog> HvtCatalogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DHTCatalog>().HasData(
                new DHTCatalog
                {
                    hvtId = 1,
                    hvtCateName = "Laptop Acer Aspire",
                    hvtCatePrice = 15000000,
                    hvtCateQty = 10,
                    hvtPicture = "acer.jpg",
                    hvtCateActive = "Active"
                },
                new DHTCatalog
                {
                    hvtId = 2,
                    hvtCateName = "Điện thoại Samsung Galaxy",
                    hvtCatePrice = 12000000,
                    hvtCateQty = 5,
                    hvtPicture = "samsung.jpg",
                    hvtCateActive = "Active"
                },
                new DHTCatalog
                {
                    hvtId = 3,
                    hvtCateName = "Duong Van Hao Product",
                    hvtCatePrice = 9999999,
                    hvtCateQty = 1,
                    hvtPicture = "hvt_hao.jpg",
                    hvtCateActive = "Active"
                },
                new DHTCatalog
                {
                    hvtId = 4,
                    hvtCateName = "Sản phẩm của Đỗ Hữu Toàn",
                    hvtCatePrice = 9999999,
                    hvtCateQty = 1,
                    hvtPicture = "do_huu_toan.jpg",
                    hvtCateActive = "Active"
                }
            );
        }
    }
}
