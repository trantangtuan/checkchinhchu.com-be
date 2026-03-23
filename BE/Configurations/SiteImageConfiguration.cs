using BE.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BE.Configurations;

public class SiteImageConfiguration : IEntityTypeConfiguration<SiteImage>
{
    public void Configure(EntityTypeBuilder<SiteImage> builder)
    {
        builder.ToTable("SiteImages");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Property(i => i.ImageData)
            .IsRequired()
            .HasColumnType("varbinary(max)");

        builder.Property(i => i.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(i => i.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(i => i.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(i => i.Hotel)
            .WithMany(h => h.Images)
            .HasForeignKey(i => i.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.FakeReport)
            .WithMany(f => f.Images)
            .HasForeignKey(i => i.FakeReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.Type);
        builder.HasIndex(i => i.HotelId);
        builder.HasIndex(i => i.FakeReportId);
    }
}
