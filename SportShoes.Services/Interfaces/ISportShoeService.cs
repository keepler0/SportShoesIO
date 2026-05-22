using SportShoes.Services.Common;
using SportShoes.Services.DTOs.SportShoe;
using SportShoes.Services.Enums;

namespace SportShoes.Services.Interfaces
{
    public interface ISportShoeService
    {
        Result<List<SportShoeListDto>> GetAll();
        Result<SportShoeUpdateDto> GetSportShoeForUpdate(int id);
        Result<SportShoeListDto> GetById(int id);
        Result<SportShoeDetailDto> GetDetail(int id);
        //Result<List<SportShoeGroupedByDto>> GetSportShoeGrouped(SportShoeGroupBy groupedBy);
        Result<List<SportShoeListDto>> GetSportShoeGrouped(SportShoeGroupBy groupedBy,
                                                                int? brandId = null,
                                                                int? sportId = null,
                                                                int? sizeId = null!);
        Result<List<SportShoeListDto>> GetSportShoeOrdered(SportShoeOrderBy? orderBy);
        Result<List<int>> GetSportShoeIds();
        Result Add(SportShoeCreateDto sportShoeCreateDto);
        Result Update(SportShoeUpdateDto sportShoeUpdateDto);
        Result Delete(int id);
    }
}
