using Microsoft.EntityFrameworkCore;
using SportShoes.Data.Interfaces;
using SportShoes.Entities;

namespace SportShoes.Data.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly ShoesDbContext _context;
        public GenreRepository(ShoesDbContext context)
        {
            _context = context;
        }
        public List<Genre> GetAll()
        {
            return _context.Genres
                           .AsNoTracking()
                           .ToList();
        }

        public IQueryable<Genre> Query()
        {
            return _context.Genres
                           .AsNoTracking()
                           .AsQueryable();
        }
    }
}
