using metin_premium_shop_backend.Entities;

namespace metin_premium_shop_backend.Repositories.Interfaces
{
    public interface IItemRepository
    {
        Task<IEnumerable<ItemEntity>> GetAllAsync();
    }
}
