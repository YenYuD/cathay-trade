using TradeApi.Contracts;
using TradeApi.Models;

namespace TradeApi.Services;

public class OrderService
{
    private readonly ProductStore _products;
    private readonly CheckoutStore _checkouts;
    private readonly TimeSpan _checkoutTtl;

    public OrderService(ProductStore products, CheckoutStore checkouts, IConfiguration configuration)
    {
        _products = products;
        _checkouts = checkouts;
        _checkoutTtl = TimeSpan.FromSeconds(configuration.GetValue("Checkout:TtlSeconds", 300));
    }

    public ValidateOrderResponse Validate(string userId, ValidateOrderRequest request)
    {
        var product = _products.Find(request.ProductId);
        if (product is null)
        {
            return Invalid(["查無此商品"]);
        }

        var errors = new List<string>();
        var stock = product.Stock;
        if (request.Quantity < 1)
        {
            errors.Add("購買數量至少為 1");
        }
        if (request.Quantity > product.MaxPerOrder)
        {
            errors.Add($"每筆最多購買 {product.MaxPerOrder} 張");
        }
        if (stock == 0)
        {
            errors.Add("已售完");
        }
        else if (request.Quantity > stock)
        {
            errors.Add($"剩餘名額不足，目前剩 {stock} 張");
        }
        if (errors.Count > 0)
        {
            return Invalid(errors);
        }

        var checkout = new Checkout
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = userId,
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            Total = product.Price * request.Quantity,
            ExpiresAt = DateTimeOffset.UtcNow.Add(_checkoutTtl)
        };
        _checkouts.Add(checkout);

        var summary = new OrderSummary(checkout.ProductId, checkout.ProductName, checkout.Quantity, checkout.UnitPrice, checkout.Total);
        return new ValidateOrderResponse(true, [], summary, checkout.Id, checkout.ExpiresAt);
    }

    private static ValidateOrderResponse Invalid(IReadOnlyList<string> errors) =>
        new(false, errors, null, null, null);
}
