using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Brand;
using SportShoes.Services.DTOs.Sport;

namespace SportShoes.Services.Interfaces
{
    public interface ISportService
    {
        Result<List<SportListDto>> GetAll();
        Result<List<int>> GetSportIds();
        Result<SportUpdateDto> GetSportForUpdate(int id);
        Result<SportListDto> GetById(int id);
        Result Add(SportCreateDto sportCreateDto);
        Result Update(SportUpdateDto sportUpdateDto);
        Result Delete(int id);
    }
}
