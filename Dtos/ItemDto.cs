namespace metin_premium_shop_backend.Dtos
{
    public class ItemDto
    {
        public int Id { get; set; }
        public int Price { get; set; }
        public int MaxQuantity { get; set; }
        public int QuantityPackageSplit { get; set; }
        public bool IsNewItem { get; set; }
        public bool IsHotItem { get; set; }
        public string NameDe { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string CategoryNameDe { get; set; } = string.Empty;
        public CategoryDto? Category { get; set; }
    }
}
