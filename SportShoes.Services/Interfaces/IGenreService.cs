using SportShoes.Entities;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Genre;

namespace SportShoes.Services.Interfaces
{
    public interface IGenreService
    {
        Result<List<GenreListDto>> GetAll();
        Result<List<int>> GetGenresIds();
        
    }
}
