using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Size;

namespace SportShoes.Services.Interfaces
{
    public interface ISizeService
    {
        Result<List<SizeListDto>> GetAll();
        Result<SizeListDto> GetById(int id);
        Result<SizeUpdateDto> GetSizeForUpdate(int id);
        Result<List<int>> GetSizesIds();
        Result Update(SizeUpdateDto sizeUpdateDto);
    }
}
