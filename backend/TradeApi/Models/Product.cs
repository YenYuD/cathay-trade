namespace TradeApi.Models;

public class Product
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required int MaxPerOrder { get; init; }
    public int Stock { get; set; }
    public object Lock { get; } = new();
}
