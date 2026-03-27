using BE.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BE.Configurations;

public class FakeReportConfiguration : IEntityTypeConfiguration<FakeReport>
{
    public void Configure(EntityTypeBuilder<FakeReport> builder)
    {
        builder.ToTable("FakeReports");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasDefaultValueSql("NEWID()");

        builder.Property(r => r.HotelName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.FakeLink)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(r => r.FakePhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(r => r.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(r => r.IsApproved)
            .HasDefaultValue(false);

        builder.HasIndex(r => r.CreatedAt);
        builder.HasIndex(r => r.IsApproved);
    }
}
