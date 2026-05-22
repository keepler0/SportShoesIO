namespace SportShoes.Services.DTOs.Sport
{
    public class SportUpdateDto
    {
        public int SportId { get; set; }
        public string SportName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
