using SportShoes.Entities;
using SportShoes.Services.DTOs.Sport;

namespace SportShoes.Services.Mappers
{
    public static class SportMapper
    {
        public static SportListDto ToSportListDto(Sport sport)
        {
            return new SportListDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName
            };
        }
        public static Sport ToSportEntity(SportCreateDto sportCreateDto)
        {
            return new Sport
            {
                SportName = sportCreateDto.SportName
            };
        }
        public static SportUpdateDto ToSportUpdateDto(Sport sport)
        {
            return new SportUpdateDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName,
                IsActive = sport.IsActive
            };
        }
        public static Sport ToSportEntity(SportUpdateDto sportUpdateDto)
        {
            return new Sport
            {
                SportId = sportUpdateDto.SportId,
                SportName = sportUpdateDto.SportName,
                IsActive = sportUpdateDto.IsActive
            };
        }
    }
}
