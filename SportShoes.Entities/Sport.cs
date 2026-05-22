namespace SportShoes.Entities
{
    public class Sport
    {
        public int SportId { get; set; }
        public string SportName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public ICollection<SportShoe> SportShoes { get; set; } = [];
    }
}
