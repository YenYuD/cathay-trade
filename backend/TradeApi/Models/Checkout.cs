namespace TradeApi.Models;

public class Checkout
{
    public required string Id { get; init; }
    public required string UserId { get; init; }
    public required string ProductId { get; init; }
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal Total { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public string? OrderId { get; set; }
    public object Lock { get; } = new();
}
