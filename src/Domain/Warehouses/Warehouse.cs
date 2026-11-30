namespace Domain.Warehouses;

public sealed class Warehouse
{
    public WarehouseId Id { get; private set; } = WarehouseId.Empty();
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Warehouse() { }

    private Warehouse(WarehouseId id, string name, string address, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Address = address;
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Utc);
    }

    public static Warehouse New(WarehouseId id, string name, string address)
        => new(id, name.Trim(), address.Trim(), DateTime.UtcNow);
}
