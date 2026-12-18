namespace TradeApi.Models;

public class Order
{
    public required string OrderId { get; init; }
    public required string UserId { get; init; }
    public required string ProductId { get; init; }
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal Total { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
