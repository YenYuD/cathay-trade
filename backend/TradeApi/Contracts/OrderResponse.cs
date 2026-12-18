namespace TradeApi.Contracts;

public record OrderResponse(
    string OrderId,
    string ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    DateTimeOffset CreatedAt);
