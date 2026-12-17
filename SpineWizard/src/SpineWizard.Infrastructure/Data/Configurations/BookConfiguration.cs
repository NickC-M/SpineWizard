using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpineWizard.Core.Entities;

namespace SpineWizard.Infrastructure.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Author)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.StockQuantity)
            .IsRequired();

        builder.ToTable("Books", table =>
        {
            table.HasCheckConstraint(
                "CK_Books_StockQuantity_NonNegative",
                "[StockQuantity] >= 0");
        });

        builder.ToTable("Books", table =>
        {
            table.HasCheckConstraint(
                "CK_Books_StockQuantity_NonNegative",
                "[StockQuantity] >= 0");

            table.HasCheckConstraint(
                "CK_Books_Price_NonNegative",
                "[Price] >= 0");
        });
    }
}