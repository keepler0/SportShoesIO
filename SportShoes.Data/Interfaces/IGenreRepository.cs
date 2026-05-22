using SportShoes.Entities;

namespace SportShoes.Data.Interfaces
{
    public interface IGenreRepository
    {
        public List<Genre> GetAll();
        public IQueryable<Genre> Query();
    }
}
