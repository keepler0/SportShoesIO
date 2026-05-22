using SportShoes.Entities;
using SportShoes.Services.DTOs.Brand;

namespace SportShoes.Services.Mappers
{
    public static class BrandMapper
    {
        public static BrandListDto ToBrandListDto(Brand brand)
        {
            return new BrandListDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                Country = brand.Country
            };
        }
        public static Brand ToBrandEntity(BrandCreateDto brandDto)
        {
            return new Brand
            {
                BrandName = brandDto.BrandName,
                Country = brandDto.Country,
                isActive = brandDto.IsActive
            };
        }

        public static BrandUpdateDto ToBrandUpdateDto(Brand brand)
        {
            return new BrandUpdateDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                Country = brand.Country,
                IsActive = brand.isActive
            };
        }

        internal static Brand ToBrandEntity(BrandUpdateDto brandUpdateDto)
        {
            return new Brand
            {
                BrandId = brandUpdateDto.BrandId,
                BrandName = brandUpdateDto.BrandName,
                Country = brandUpdateDto.Country,
                isActive = brandUpdateDto.IsActive
            };
        }
    }
}
