using metin_premium_shop_backend.Dtos;
using metin_premium_shop_backend.Entities;
using metin_premium_shop_backend.Repositories.Interfaces;
using metin_premium_shop_backend.Services.Interfaces;

namespace metin_premium_shop_backend.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repo;
        public ItemService(IItemRepository repo) => _repo = repo;

        public async Task<IEnumerable<ItemDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return items.Select(MapToDto);
        }

        private static ItemDto MapToDto(ItemEntity item) => new()
        {
            Id = item.Id,
            Price = item.Price,
            MaxQuantity = item.MaxQuantity,
            IsNewItem = item.IsNewItem,
            IsHotItem = item.IsHotItem,
            NameDe = item.Localization?.NameDe ?? string.Empty,
            NameEn = item.Localization?.NameEn ?? string.Empty,
            Category = item.ShopCategory is null ? null : MapToCategoryDto(item.ShopCategory)
        };

        private static CategoryDto MapToCategoryDto(ShopCategoryEntity category) => new()
        {
            Id = category.Id,
            NameDe = category.NameDe,
            NameEn = category.NameEn,
            ParentCategory = category.ParentCategory is null ? null : MapToCategoryDto(category.ParentCategory)
        };
    }
}
