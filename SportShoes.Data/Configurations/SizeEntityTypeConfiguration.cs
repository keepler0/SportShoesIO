using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoes.Entities;

namespace SportShoes.Data.Configurations
{
    public class SizeEntityTypeConfiguration : IEntityTypeConfiguration<Size>
    {
        public void Configure(EntityTypeBuilder<Size> builder)
        {
            builder.HasIndex(z => z.Number)
                   .IsUnique()
                   .HasDatabaseName("IX_Sizes_Number");

            builder.Property(z => z.Number)
                   .IsRequired()
                   .HasColumnType("decimal(3,1)");
        }
    }
}
