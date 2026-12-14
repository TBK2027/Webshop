using GamerGear.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GamerGear.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedOnAdd();
        builder.Property(order => order.CreatedAt).HasColumnType("datetime(6)").IsRequired()
            .HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        builder.Property(order => order.Status).HasConversion<int>().IsRequired();
        builder.Property(order => order.TotalPrice).IsRequired();
        builder.HasOne(order => order.User).WithMany().HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(order => order.Items).WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedOnAdd();
        builder.Property(item => item.ProductName).HasMaxLength(150).IsRequired();
        builder.Property(item => item.UnitPrice).IsRequired();
        builder.Property(item => item.Quantity).IsRequired();
    }
}
