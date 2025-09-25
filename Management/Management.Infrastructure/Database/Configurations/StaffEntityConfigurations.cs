using Management.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Management.Infrastructure.Database.Configurations;

public class StaffEntityConfigurations : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.FirstName)
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.LastName)
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.UserName)
            .HasMaxLength(20)
            .IsRequired();

        builder
            .Property(x => x.UserName)
            .HasMaxLength(50)
            .IsRequired();
    }
}