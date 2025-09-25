using Management.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Management.Infrastructure.Database.Configurations;

public class TableEntityConfigurations : IEntityTypeConfiguration<Table>
{
    public void Configure(EntityTypeBuilder<Table> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Title)
            .HasMaxLength(7)
            .IsRequired();

        builder
            .HasMany(x => x.Orders)
            .WithOne(x => x.Table)
            .HasForeignKey(x => x.TableId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();
    }
}