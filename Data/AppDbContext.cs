using metin_premium_shop_backend.Entities;
using Microsoft.EntityFrameworkCore;

namespace metin_premium_shop_backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<ItemEntity> Items { get; set; }
        public DbSet<ItemLocalizationEntity> ItemLocalizations { get; set; }
        public DbSet<ShopCategoryEntity> ShopCategory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemEntity>()
                .HasOne(i => i.Localization)
                .WithOne(i => i.Item)
                .HasForeignKey<ItemEntity>(i => i.LocalizationId);

            modelBuilder.Entity<ShopCategoryEntity>()
               .HasOne(c => c.ParentCategory)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
