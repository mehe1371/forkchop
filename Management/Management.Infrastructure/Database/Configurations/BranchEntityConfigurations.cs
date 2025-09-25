using Management.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Management.Infrastructure.Database.Configurations;

public class BranchEntityConfigurations : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Title)
            .HasMaxLength(50)
            .IsRequired();

        builder
            .Property(x => x.Address)
            .HasMaxLength(200)
            .IsRequired();

        builder
            .HasMany(x => x.Floors)
            .WithOne()
            .IsRequired();
    }
}