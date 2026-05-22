namespace SportShoes.Entities
{
    public class Brand
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; } = null!;
        public string Country { get; set; } = null!;
        public bool isActive { get; set; } = true;
        public ICollection<SportShoe> SportShoes { get; set; } = [];
    }
}
