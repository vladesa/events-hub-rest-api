using Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class EventImageConfiguration : IEntityTypeConfiguration<EventImage>
{
    public void Configure(EntityTypeBuilder<EventImage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new EventImageId(x));

        builder.Property(x => x.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.EventId)
            .HasConversion(x => x.Value, x => new EventId(x));

        builder.HasOne(x => x.Event)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}