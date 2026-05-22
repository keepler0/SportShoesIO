namespace SportShoes.Entities
{
    public class Size
    {
        public int SizeId { get; set; }
        public decimal Number { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<SportShoe> SportShoes { get; set; } = [];
    }
}
