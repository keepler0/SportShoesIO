using SportShoes.Entities;

namespace SportShoes.Data.Interfaces
{
    public interface ISizeRepository
    {
        List<Size> GetAll();
        Size? GetById(int id);
        IQueryable<Size> Query();
        void Update(Size size);
        bool Exist(decimal number, int? id = null);
    }
}
