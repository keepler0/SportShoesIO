using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoes.Entities;

namespace SportShoes.Data.Configurations
{
    public class SportEntityTypeConfiguration : IEntityTypeConfiguration<Sport>
    {
        public void Configure(EntityTypeBuilder<Sport> builder)
        {
            builder.HasIndex(s => s.SportName)
                   .IsUnique()
                   .HasDatabaseName("IX_Sports_SportName");

            builder.Property(s => s.SportName)
                   .IsRequired()
                   .HasMaxLength(50);
        }
    }
}
