using SportShoes.Data.Interfaces;

namespace SportShoes.Data
{
    public interface IUnitOfWork
    {
        public IBrandRepository Brands { get; }
        public ISportRepository Sports { get; }
        public IGenreRepository Genres { get; }
        public ISizeRepository Sizes { get; }
        public ISportShoeRepository SportShoes { get; }
        void Save();
    }
}
