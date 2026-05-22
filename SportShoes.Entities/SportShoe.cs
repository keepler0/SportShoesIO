namespace SportShoes.Entities
{
    public class SportShoe
    {
        public int SportShoeId { get; set; }
        public string Model { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public bool IsActive { get; set; } = true;

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public int SizeId { get; set; }
        public Size? Size { get; set; }
        public int SportId { get; set; }
        public Sport? Sport { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}
