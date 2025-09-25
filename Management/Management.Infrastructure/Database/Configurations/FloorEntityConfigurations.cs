using Management.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Management.Infrastructure.Database.Configurations;

public class FloorEntityConfigurations : IEntityTypeConfiguration<Floor>
{
    public void Configure(EntityTypeBuilder<Floor> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasMany(x => x.Tables)
            .WithOne(x => x.Floor)
            .HasForeignKey(x => x.FloorId)
            .IsRequired();
    }
}