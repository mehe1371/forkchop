using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Domain.Entities;

namespace Orders.Infrastructure.Database.Configurations;

public class OrderEntityConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne(x => x.Server)
            .WithMany()
            .HasForeignKey(x => x.ServerId)
            .IsRequired();

        builder
            .HasOne(x => x.Expo)
            .WithMany()
            .HasForeignKey(x => x.ExpoId);

        builder
            .HasOne(x => x.Table)
            .WithMany()
            .IsRequired();

        builder
            .HasMany(x => x.Items)
            .WithOne(x => x.Order)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();
    }
}