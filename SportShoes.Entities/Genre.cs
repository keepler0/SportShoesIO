namespace SportShoes.Entities
{
    public class Genre
    {
        public int GenreId { get; set; }
        public string GenreName { get; set; } = null!;
        public bool IsActive { get; set; }
        public ICollection<SportShoe> SportShoes { get; set; } = [];
    }
}
