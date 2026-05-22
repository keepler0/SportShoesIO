using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoes.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoes.Data.Configurations
{
    public class SportShoeEntityTypeConfiguration : IEntityTypeConfiguration<SportShoe>
    {
        public void Configure(EntityTypeBuilder<SportShoe> builder)
        {
            builder.HasIndex(s => new { s.Model, s.BrandId, s.SizeId })
                   .IsUnique()
                   .HasDatabaseName("IX_SportShoes_Model_Brand_Size");

            builder.Property(s => s.Model)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(s => s.Price)
                   .IsRequired()
                   .HasColumnType("decimal(9,2)");

            builder.Property(s => s.BrandId)
                   .IsRequired();

            builder.Property(s => s.SizeId)
                   .IsRequired();

            builder.Property(s => s.SportId)
                   .IsRequired();
            //builder.Property(s => s.SizeId)
            //       .IsRequired(); //TODO:Aplicar genero requerido

            builder.HasOne(s => s.Brand)
                   .WithMany(b => b.SportShoes)
                   .HasForeignKey(s => s.BrandId);

            builder.HasOne(s => s.Size)
                   .WithMany(z => z.SportShoes)
                   .HasForeignKey(s => s.SizeId);

            builder.HasOne(s => s.Sport)
                   .WithMany(sp => sp.SportShoes)
                   .HasForeignKey(s => s.SportId);

            builder.HasOne(s => s.Genre)
                   .WithMany(g => g.SportShoes)
                   .HasForeignKey(s => s.GenreId);
        }
    }
}
