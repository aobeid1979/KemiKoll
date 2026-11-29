using KemiKoll.Domain.SafetyDataSheets;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KemiKoll.Infrastructure.Persistence.Configurations;

/// <summary>
/// How a <see cref="StoredDataSheetFile"/> is stored: table <c>safety_data_sheet_files</c>.
/// </summary>
internal sealed class StoredDataSheetFileConfiguration : IEntityTypeConfiguration<StoredDataSheetFile>
{
    public void Configure(EntityTypeBuilder<StoredDataSheetFile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("safety_data_sheet_files");

        builder.HasKey(file => file.SheetId);

        builder.Property(file => file.SheetId)
            .HasColumnName("sheet_id")
            .ValueGeneratedNever();

        // PostgreSQL "bytea": binary data, up to 1 GB; the application allows 20 MB.
        builder.Property(file => file.Content)
            .HasColumnName("content")
            .IsRequired();

        builder.Property(file => file.SizeBytes)
            .HasColumnName("size_bytes");

        builder.Property(file => file.StoredAt)
            .HasColumnName("stored_at");

        // At most one file per data sheet. Deleting the data sheet (or its product) deletes the file.
        builder.HasOne<SafetyDataSheet>()
            .WithOne()
            .HasForeignKey<StoredDataSheetFile>(file => file.SheetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
