using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoes.Entities;

namespace SportShoes.Data.Configurations
{
    public class BrandEntityTypeConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.HasIndex(b => b.BrandName)
                   .IsUnique()
                   .HasDatabaseName("IX_Brands_BrandName");

            builder.Property(b => b.BrandName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(b => b.Country).IsRequired();
        }
    }
}
