using SportShoes.Entities;
using SportShoes.Services.DTOs.SportShoe;

namespace SportShoes.Services.Mappers
{
    public static class SportShoeMapper
    {
        public static SportShoe ToSportShoeEntity(SportShoeCreateDto sportShoeCreateDto)
        {
            return new SportShoe
            {
                Model = sportShoeCreateDto.Model,
                Price = sportShoeCreateDto.Price,
                ReleaseDate = sportShoeCreateDto.ReleaseDate,
                BrandId = sportShoeCreateDto.BrandId,
                SizeId = sportShoeCreateDto.SizeId,
                SportId = sportShoeCreateDto.SportId,
                GenreId = sportShoeCreateDto.GenreId,
            };
        }
        public static SportShoe ToSportShoeEntity(SportShoeUpdateDto sportShoeUpdateDto)
        {
            return new SportShoe
            {
                SportShoeId = sportShoeUpdateDto.SportShoeId,
                Model = sportShoeUpdateDto.Model,
                Price = sportShoeUpdateDto.Price,
                ReleaseDate = sportShoeUpdateDto.ReleaseDate,
                BrandId = sportShoeUpdateDto.BrandId,
                SizeId = sportShoeUpdateDto.SizeId,
                SportId = sportShoeUpdateDto.SportId,
                GenreId = sportShoeUpdateDto.GenreId,
                IsActive = sportShoeUpdateDto.IsActive
            };
        }
        public static SportShoeListDto ToSportShoeListDto(SportShoe sportShoe)
        {
            return new SportShoeListDto
            {
                SportShoeId = sportShoe.SportShoeId,
                Model = sportShoe.Model,
                Price = sportShoe.Price,
                ReleaseDate = sportShoe.ReleaseDate,
                BrandName = sportShoe.Brand!.BrandName,
                SportName = sportShoe.Sport!.SportName,
                Size = sportShoe.Size!.Number,
                GenreName = sportShoe.Genre!.GenreName
            };
        }
        public static SportShoeUpdateDto ToSportShoeUpdateDto(SportShoe sportShoe)
        {
            return new SportShoeUpdateDto
            {
                SportShoeId = sportShoe.SportShoeId,
                Model = sportShoe.Model,
                Price = sportShoe.Price,
                ReleaseDate = sportShoe.ReleaseDate,
                BrandId = sportShoe.BrandId,
                SportId = sportShoe.SportId,
                SizeId = sportShoe.SizeId,
                GenreId = sportShoe.GenreId,
                IsActive = sportShoe.IsActive
            };
        }

        public static SportShoeDetailDto ToSportShoeDetailDto(SportShoe sportShoe)
        {
            throw new NotImplementedException();
        }
    }
}
