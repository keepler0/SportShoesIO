using Microsoft.EntityFrameworkCore;
using SportShoes.Data.Interfaces;
using SportShoes.Entities;

namespace SportShoes.Data.Repositories
{
    public class SportShoeRepository : ISportShoeRepository
    {
        private readonly ShoesDbContext _context;
        public SportShoeRepository(ShoesDbContext context)
        {
            _context = context;
        }
        public void Add(SportShoe sportShoe)
        {
            _context.SportShoes.Add(sportShoe);
        }

        public void Delete(int id)
        {
            var sportShoeToDelete = _context.SportShoes.Find(id);
            if (sportShoeToDelete is null) return;
            _context.SportShoes.Remove(sportShoeToDelete);
        }

        public bool Exist(string model, int brandId, int sportId, int sizeId, int? id = null)
        {
            var sportShoeInDb = _context.SportShoes.FirstOrDefault(s => s.Model == model &&
                                                                    s.BrandId == brandId &&
                                                                    s.SportId == sportId &&
                                                                    s.SizeId == sizeId &&
                                                                    s.SportShoeId != id);
            return sportShoeInDb != null;
        }

        public List<SportShoe> GetAll()
        {
            return _context.SportShoes
                           .Include(s => s.Brand)
                           .Include(s => s.Sport)
                           .Include(s => s.Size)
                           .Include(s => s.Genre)
                           .AsNoTracking()
                           .ToList();
        }

        public SportShoe? GetById(int id)
        {
            var sportShoeInDb = _context.SportShoes.Include(s => s.Brand)
                                                   .Include(s => s.Sport)
                                                   .Include(s => s.Size)
                                                   .Include(s => s.Genre)
                                                   .FirstOrDefault(s => s.SportShoeId == id);
            return sportShoeInDb;
        }

        public IQueryable<SportShoe> Query()
        {
            return _context.SportShoes.Include(s => s.Brand)
                                      .Include(s => s.Sport)
                                      .Include(s => s.Size)
                                      .Include(s => s.Genre)
                                      .AsNoTracking()
                                      .AsQueryable();
        }

        public void Update(SportShoe sportShoe)
        {
            _context.SportShoes.Update(sportShoe);
        }
    }
}
