namespace SportShoes.Services.DTOs.SportShoe
{
    public class SportShoeListDto
    {
        public int SportShoeId { get; set; }
        public string Model { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string BrandName { get; set; } = null!;
        public string SportName { get; set; } = null!;
        public decimal Size { get; set; }
        public string? GenreName { get; set; }
    }
}
