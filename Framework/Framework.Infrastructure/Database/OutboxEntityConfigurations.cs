using Framework.Infrastructure.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Framework.Infrastructure.Database;

public class OutboxEntityConfigurations : IEntityTypeConfiguration<OutboxEvent>
{
    public void Configure(EntityTypeBuilder<OutboxEvent> builder)
    {
        builder
            .Property(e => e.Id)
            .ValueGeneratedNever();

        builder
            .Property(e => e.Payload)
            .HasMaxLength(-1)
            .IsRequired();

        builder
            .Property(e => e.Type)
            .IsRequired()
            .HasMaxLength(200)
            .HasConversion(
                type => type.AssemblyQualifiedName!,
                type => Type.GetType(type)!
            );
    }
}