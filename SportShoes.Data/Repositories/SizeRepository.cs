using Microsoft.EntityFrameworkCore;
using SportShoes.Data.Interfaces;
using SportShoes.Entities;

namespace SportShoes.Data.Repositories
{
    public class SizeRepository : ISizeRepository
    {
        private readonly ShoesDbContext _context;
        public SizeRepository(ShoesDbContext context)
        {
            _context = context;
        }
        public bool Exist(decimal number, int? id = null)
        {
            return _context.Sizes
                           .AsNoTracking()
                           .Any(z => z.Number == number &&
                                     z.SizeId != id);
        }

        public List<Size> GetAll()
        {
            return _context.Sizes
                           .AsNoTracking()
                           .ToList();
        }

        public Size? GetById(int id)
        {
            return _context.Sizes.Find(id);
        }

        public IQueryable<Size> Query()
        {
            return _context.Sizes
                           .AsNoTracking()
                           .AsQueryable();
        }

        public void Update(Size size)
        {
            _context.Sizes
                    .Update(size);
        }
    }
}
