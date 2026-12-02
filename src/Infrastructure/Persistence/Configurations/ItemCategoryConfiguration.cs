using Domain.Categories;
using Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ItemCategoryConfiguration : IEntityTypeConfiguration<ItemCategory>
{
    public void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.ToTable("item_categories");
        builder.HasKey(x => new { x.ItemId, x.CategoryId });
        builder.Property(x => x.ItemId)
            .HasConversion(id => id.Value, value => new ItemId(value));
        builder.Property(x => x.CategoryId)
            .HasConversion(id => id.Value, value => new CategoryId(value));

        builder.HasOne(x => x.Item)
            .WithMany(x => x.ItemCategories)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_item_categories_items_item_id");

        builder.HasOne(x => x.Category)
            .WithMany(x => x.ItemCategories)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_item_categories_categories_category_id");
    }
}
