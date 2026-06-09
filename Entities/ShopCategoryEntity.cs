namespace metin_premium_shop_backend.Entities
{
    public class ShopCategoryEntity
    {
        public int Id { get; set; }
        
        public string NameDe { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;

        public int? ParentCategoryId { get; set; }
        public ShopCategoryEntity? ParentCategory { get; set; }

        public ICollection<ShopCategoryEntity> SubCategories { get; set; } = [];
    }
}
