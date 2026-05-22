using Microsoft.EntityFrameworkCore;
using SportShoes.Data.Interfaces;
using SportShoes.Entities;

namespace SportShoes.Data.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ShoesDbContext _context;

        public BrandRepository(ShoesDbContext context)
        {
            _context = context;
        }

        public void Add(Brand brand)
        {
            try
            {
                _context.Brands
                        .Add(brand);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                var brandInDb = _context.Brands.Find(id);
                if (brandInDb is null) return;
                _context.Brands.Remove(brandInDb);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Exists(string brandName, int? id = null)
        {
            try
            {
                return _context.Brands
                               .AsNoTracking()
                               .Any(b => b.BrandName == brandName &&
                                         b.BrandId != id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Brand> GetAll()
        {
            try
            {
                return _context.Brands
                               .AsNoTracking()
                               .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Brand? GetById(int id)
        {
            try
            {
                return _context.Brands
                               .Find(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool HasSportShoes(int id)
        {
            try
            {
                return _context.SportShoes
                               .Any(s => s.BrandId == id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IQueryable<Brand> Query()
        {
            try
            {
                return _context.Brands
                               .AsNoTracking()
                               .AsQueryable();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Update(Brand brand)
        {
            try
            {
                _context.Brands.Update(brand);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
