using SportShoes.Entities;

namespace SportShoes.Data.Interfaces
{
    public interface IBrandRepository
    {
        List<Brand> GetAll();
        Brand? GetById(int id);
        IQueryable<Brand> Query();
        void Add(Brand brand);
        void Update(Brand brand);
        void Delete(int id);
        bool Exists(string brandName,int? id=null);
        bool HasSportShoes(int id);
    }
}
