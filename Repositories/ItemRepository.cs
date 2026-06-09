using metin_premium_shop_backend.Data;
using metin_premium_shop_backend.Entities;
using metin_premium_shop_backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace metin_premium_shop_backend.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _db;
        public ItemRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<ItemEntity>> GetAllAsync()
        {
            var items = await _db.Items
                .Include(i => i.Localization)
                .Include(i => i.ShopCategory)
                    .ThenInclude(c => c.ParentCategory)
                .AsNoTracking()
                .ToListAsync();

            return items;
        }
    }
}
