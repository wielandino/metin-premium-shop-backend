namespace metin_premium_shop_backend.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string NameDe { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public CategoryDto? ParentCategory { get; set; }
    }
}
