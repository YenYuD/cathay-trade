namespace TradeApi.Contracts;

public record OrderSummary(string ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Total);

public record ValidateOrderResponse(
    bool Valid,
    IReadOnlyList<string> Errors,
    OrderSummary? Summary,
    string? CheckoutId,
    DateTimeOffset? ExpiresAt);
