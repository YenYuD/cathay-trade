namespace TradeApi.Contracts;

public record ProductResponse(string Id, string Name, decimal Price, int Stock, int MaxPerOrder);
