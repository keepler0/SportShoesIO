namespace SportShoes.Services.DTOs.Sport
{
    public class SportCreateDto
    {
        public string SportName { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
