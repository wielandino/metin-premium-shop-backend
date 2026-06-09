namespace metin_premium_shop_backend.Entities
{
    public class ItemEntity
    {
        public int Id { get; set; }
        public int Price { get; set; } = 0;

        public int MaxQuantity { get; set; } = 0;
        public int QuantityPackageSplit { get; set; } = 0;

        public bool IsNewItem { get; set; } = false;
        public bool IsHotItem { get; set; } = false;



        public int LocalizationId { get; set; }
        public ItemLocalizationEntity Localization { get; set; } = null!;

        public int ShopCategoryId { get; set; }
        public ShopCategoryEntity ShopCategory { get; set; } = null!;

    }
}
