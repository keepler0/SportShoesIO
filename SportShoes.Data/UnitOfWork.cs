using SportShoes.Data.Interfaces;

namespace SportShoes.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShoesDbContext _context;
        public UnitOfWork(ShoesDbContext context,
                          IBrandRepository brands,
                          ISportRepository sports,
                          IGenreRepository genres,
                          ISizeRepository sizes,
                          ISportShoeRepository sportShoes)
        {
            _context = context;
            SportShoes = sportShoes;    
            Brands = brands;
            Sports = sports;
            Genres = genres;
            Sizes = sizes;
            
        }
        public IBrandRepository Brands { get; }
        public ISportRepository Sports { get; }
        public IGenreRepository Genres { get; }
        public ISizeRepository Sizes { get; }
        public ISportShoeRepository SportShoes { get; set; }

        public void Save()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
