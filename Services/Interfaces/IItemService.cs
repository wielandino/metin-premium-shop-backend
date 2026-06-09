using metin_premium_shop_backend.Dtos;

namespace metin_premium_shop_backend.Services.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetAllAsync();
    }
}
