using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Brand;

namespace SportShoes.Services.Interfaces
{
    public interface IBrandService
    {
        Result<List<BrandListDto>> GetAll();
        Result<List<int>> GetBrandIds();
        Result<BrandUpdateDto> GetBrandForUpdate(int id);
        Result<BrandListDto> GetById(int id);
        Result Add(BrandCreateDto brandCreateDto);
        Result Update(BrandUpdateDto brandUpdateDto);
        Result Delete(int id);
        
    }
}
