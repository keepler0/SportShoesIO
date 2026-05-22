using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SportShoes.Data;
using SportShoes.Data.Interfaces;
using SportShoes.Data.Repositories;
using SportShoes.Entities;
using SportShoes.Services.Interfaces;
using SportShoes.Services.Services;
using SportShoes.Services.Validators;

namespace SportShoes.IoC
{
    public static class DependencyInjectionContainer
    {
        public static IServiceProvider Configure()
        {
            var services = new ServiceCollection();
            services.AddDbContext<ShoesDbContext>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            #region Brand
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IValidator<Brand>, BrandValidator>();
            #endregion

            #region Sport
            services.AddScoped<ISportRepository, SportRepository>();
            services.AddScoped<ISportService, SportService>();
            services.AddScoped<IValidator<Sport>, SportValidator>();
            #endregion

            #region Size
            services.AddScoped<ISizeRepository, SizeRepository>();
            services.AddScoped<ISizeService, SizeService>();
            services.AddScoped<IValidator<Size>, SizeValidator>();
            #endregion
            #region Genre
            services.AddScoped<IGenreRepository, GenreRepository>();
            services.AddScoped<IGenreService, GenreService>();
            #endregion

            #region SportShoe
            services.AddScoped<ISportShoeRepository, SportShoeRepository>();
            services.AddScoped<ISportShoeService, SportShoeService>();
            services.AddScoped<IValidator<SportShoe>, SportShoeValidator>();
            #endregion

            return services.BuildServiceProvider();
        }
    }
}
