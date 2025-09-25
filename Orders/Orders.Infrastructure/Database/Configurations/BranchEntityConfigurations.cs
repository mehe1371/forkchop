using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders.Domain.Entities;

namespace Orders.Infrastructure.Database.Configurations;

public class BranchEntityConfigurations : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder
            .HasMany(x => x.Menus)
            .WithOne(x => x.Branch)
            .HasForeignKey(x => x.BranchId)
            .IsRequired();

        builder
            .HasMany(x => x.Floors)
            .WithOne()
            .IsRequired();
    }
}