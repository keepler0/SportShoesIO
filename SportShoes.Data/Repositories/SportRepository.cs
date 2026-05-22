using Microsoft.EntityFrameworkCore;
using SportShoes.Data.Interfaces;
using SportShoes.Entities;

namespace SportShoes.Data.Repositories
{
    public class SportRepository : ISportRepository
    {
        private readonly ShoesDbContext _context;
        public SportRepository(ShoesDbContext context)
        {
            _context = context;
        }
        public void Add(Sport sport)
        {
            _context.Sports.Add(sport);
        }

        public void Delete(int id)
        {
            var sportInDb = _context.Sports.Find(id);
            if (sportInDb == null) return;
            _context.Sports.Remove(sportInDb);
        }

        public bool Exists(string sportName, int? id = null)
        {
            return _context.Sports
                           .AsNoTracking()
                           .Any(s => s.SportName == sportName &&
                                     s.SportId != id);
        }

        public List<Sport> GetAll()
        {
            return _context.Sports
                           .AsNoTracking()
                           .ToList();
        }

        public Sport? GetById(int id)
        {
            return _context.Sports
                           .Find(id);
        }

        public bool HasSportShoes(int id)
        {
            return _context.SportShoes
                           .Any(s => s.SportId == id);
        }

        public IQueryable<Sport> Query()
        {
            return _context.Sports
                           .AsNoTracking()
                           .AsQueryable();
        }

        public void Update(Sport sport)
        {
            _context.Sports
                    .Update(sport);
        }
    }
}
