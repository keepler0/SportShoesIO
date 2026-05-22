using SportShoes.Entities;
using SportShoes.Services.DTOs.Size;

namespace SportShoes.Services.Mappers
{
    public static class SizeMapper
    {
        public static SizeListDto ToSizeListDto(Size size)
        {
            return new SizeListDto
            {
                SizeId = size.SizeId,
                Number = size.Number
            };
        }
        public static SizeUpdateDto ToSizeUpdateDto(Size size)
        {
            return new SizeUpdateDto
            {
                SizeId = size.SizeId,
                Number = size.Number,
                IsActive = size.IsActive
            };
        }
        public static Size ToSizeEntity(SizeUpdateDto sizeUpdateDto)
        {
            return new Size
            {
                SizeId = sizeUpdateDto.SizeId,
                Number = sizeUpdateDto.Number,
                IsActive = sizeUpdateDto.IsActive
            };
        }
    }
}
