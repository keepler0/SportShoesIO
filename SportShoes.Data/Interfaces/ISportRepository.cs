using SportShoes.Entities;

namespace SportShoes.Data.Interfaces
{
    public interface ISportRepository
    {
        List<Sport> GetAll();
        Sport? GetById(int id);
        IQueryable<Sport> Query();
        void Add(Sport sport);
        void Update(Sport sport);
        void Delete(int id);
        bool Exists(string sportName, int? id = null);
        bool HasSportShoes(int id);
    }
}
