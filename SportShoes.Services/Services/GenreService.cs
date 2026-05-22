using SportShoes.Data;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Genre;
using SportShoes.Services.Interfaces;

namespace SportShoes.Services.Services
{
    public class GenreService : IGenreService
    {
        private readonly IUnitOfWork _unitOfWork;
        public GenreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Result<List<GenreListDto>> GetAll()
        {
            var genres = _unitOfWork.Genres.GetAll().Select(g => new GenreListDto
            {
                GenreId = g.GenreId,
                GenreName = g.GenreName
            })
                                                    .ToList();
            return Result<List<GenreListDto>>.Success(genres);
        }

        public Result<List<int>> GetGenresIds()
        {
            var ids = _unitOfWork.Genres.GetAll().Select(g => g.GenreId).ToList();
            if (ids is null || ids.Count == 0)
            {
                return Result<List<int>>.Failure("Error al conseguir los ids");
            }
            return Result<List<int>>.Success(ids);
        }
    }
}
