using Authentication.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Authentication.Infrastructure.Database.Configurations;

internal class UserEntityConfigurations : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.UserName)
            .HasMaxLength(40)
            .IsRequired();

        builder
            .Property(x => x.DisplayName)
            .HasMaxLength(40);

        builder
            .Property(x => x.Roles)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .HasMany(x => x.Sessions)
            .WithOne()
            .IsRequired();
    }
}