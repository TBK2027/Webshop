using GamerGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GamerGear.Infrastructure.Configurations;
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.Name).IsRequired().HasMaxLength(150);
        builder.Property(e => e.Category).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Brand).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Price).IsRequired();
        builder.Property(e => e.Badge).IsRequired().HasMaxLength(30);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Image).IsRequired().HasMaxLength(1000);
        builder.Property(e => e.CreatedAt).HasColumnType("datetime(6)").IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder.HasIndex(e => e.Name).IsUnique();
        builder.HasIndex(e => e.Category);
        builder.HasIndex(e => e.Brand);
    }
}
