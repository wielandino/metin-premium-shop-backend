namespace metin_premium_shop_backend.Entities
{
    public class ItemLocalizationEntity
    {
        public int Id { get; set; }
        
        public string NameDe { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;

        public string DescriptionDe { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;



        public required ItemEntity Item { get; set; }
    }
}
