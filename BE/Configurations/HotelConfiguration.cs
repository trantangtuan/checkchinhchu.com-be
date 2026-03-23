using BE.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BE.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(h => h.Slug)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(h => h.Phone)
            .HasMaxLength(20);

        builder.Property(h => h.ZaloPhone)
            .HasMaxLength(20);

        builder.Property(h => h.FacebookUrl)
            .HasMaxLength(500);

        builder.Property(h => h.OtherLink)
            .HasMaxLength(500);

        builder.Property(h => h.Email)
            .HasMaxLength(100);

        builder.Property(h => h.Description)
            .HasMaxLength(2000);

        builder.Property(h => h.Address)
            .HasMaxLength(500);

        builder.Property(h => h.StarRating)
            .IsRequired(false);


        builder.Property(h => h.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.HasIndex(h => h.Slug)
            .IsUnique();

        builder.HasIndex(h => h.Name);
    }
}
