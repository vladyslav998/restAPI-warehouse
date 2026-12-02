using Domain.Items;
using Domain.Warehouses;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("items", table =>
            table.HasCheckConstraint("ck_items_quantity_nonnegative", "quantity >= 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(id => id.Value, value => new ItemId(value));
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.HasIndex(x => x.Title).IsUnique();
        builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Quantity).HasPrecision(18, 3).IsRequired();
        builder.Property(x => x.WarehouseId)
            .HasConversion(id => id.Value, value => new WarehouseId(value))
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasColumnType("timestamp with time zone")
            .IsRequired();
        builder.Property(x => x.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasColumnType("timestamp with time zone");

        builder.HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(x => x.Attributes, attributes =>
        {
            attributes.ToJson("attributes");
            attributes.Property(x => x.Sku).HasJsonPropertyName("sku");
            attributes.Property(x => x.Unit).HasJsonPropertyName("unit");
            attributes.Property(x => x.Weight).HasJsonPropertyName("weight");
            attributes.Property(x => x.Manufacturer).HasJsonPropertyName("manufacturer");
        });
        builder.Navigation(x => x.Attributes).IsRequired();
    }
}
