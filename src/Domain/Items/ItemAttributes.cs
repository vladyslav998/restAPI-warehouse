using Domain.Common;

namespace Domain.Items;

/// <summary>
/// Optional technical details of an inventory item. EF Core stores this object
/// in one PostgreSQL jsonb column owned by Item.
/// </summary>
public sealed class ItemAttributes : ValueObject
{
    public string? Sku { get; private set; }
    public string? Unit { get; private set; }
    public decimal? Weight { get; private set; }
    public string? Manufacturer { get; private set; }

    private ItemAttributes() { }

    private ItemAttributes(string? sku, string? unit, decimal? weight, string? manufacturer)
    {
        Sku = Normalize(sku);
        Unit = Normalize(unit);
        Weight = weight;
        Manufacturer = Normalize(manufacturer);
    }

    public static ItemAttributes Empty() => new(null, null, null, null);

    public static ItemAttributes Create(
        string? sku,
        string? unit,
        decimal? weight,
        string? manufacturer)
        => new(sku, unit, weight, manufacturer);

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Sku;
        yield return Unit;
        yield return Weight;
        yield return Manufacturer;
    }
}
