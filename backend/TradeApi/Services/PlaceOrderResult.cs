using TradeApi.Contracts;

namespace TradeApi.Services;

public record PlaceOrderResult(OrderResponse? Order, bool Created, int Status, string? Code, string? Title)
{
    public static PlaceOrderResult Success(OrderResponse order, bool created) =>
        new(order, created, created ? StatusCodes.Status201Created : StatusCodes.Status200OK, null, null);

    public static PlaceOrderResult Fail(int status, string code, string title) =>
        new(null, false, status, code, title);
}
