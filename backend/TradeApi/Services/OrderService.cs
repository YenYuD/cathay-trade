using System.Collections.Concurrent;
using TradeApi.Contracts;
using TradeApi.Models;

namespace TradeApi.Services;

public class OrderService
{
    private readonly ProductStore _products;
    private readonly CheckoutStore _checkouts;
    private readonly TimeSpan _checkoutTtl;
    private readonly ConcurrentDictionary<string, Order> _orders = new();
    private long _sequence;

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

    public PlaceOrderResult Place(string userId, string checkoutId)
    {
        var checkout = _checkouts.Get(checkoutId);
        if (checkout is null || checkout.UserId != userId)
        {
            return PlaceOrderResult.Fail(StatusCodes.Status404NotFound, "CHECKOUT_NOT_FOUND", "找不到這筆確認單，請重新檢核");
        }

        lock (checkout.Lock)
        {
            if (checkout.OrderId is not null)
            {
                return PlaceOrderResult.Success(ToResponse(_orders[checkout.OrderId]), created: false);
            }

            if (DateTimeOffset.UtcNow > checkout.ExpiresAt)
            {
                return PlaceOrderResult.Fail(StatusCodes.Status410Gone, "CHECKOUT_EXPIRED", "確認單已過期，請重新檢核");
            }

            var product = _products.Find(checkout.ProductId);
            if (product is null)
            {
                return PlaceOrderResult.Fail(StatusCodes.Status404NotFound, "CHECKOUT_NOT_FOUND", "找不到這筆確認單，請重新檢核");
            }

            lock (product.Lock)
            {
                if (product.Stock < checkout.Quantity)
                {
                    var title = product.Stock == 0 ? "已售完" : $"剩餘名額不足，目前剩 {product.Stock} 張";
                    return PlaceOrderResult.Fail(StatusCodes.Status409Conflict, "INSUFFICIENT_STOCK", title);
                }
                product.Stock -= checkout.Quantity;
            }

            var now = DateTimeOffset.UtcNow;
            var order = new Order
            {
                OrderId = NextOrderId(now),
                UserId = userId,
                ProductId = checkout.ProductId,
                ProductName = checkout.ProductName,
                Quantity = checkout.Quantity,
                UnitPrice = checkout.UnitPrice,
                Total = checkout.Total,
                CreatedAt = now
            };
            _orders[order.OrderId] = order;
            checkout.OrderId = order.OrderId;

            return PlaceOrderResult.Success(ToResponse(order), created: true);
        }
    }

    private string NextOrderId(DateTimeOffset now)
    {
        var sequence = Interlocked.Increment(ref _sequence);
        var date = now.ToOffset(TimeSpan.FromHours(8)).ToString("yyyyMMdd");
        return $"ORD{date}{sequence:D6}";
    }

    private static OrderResponse ToResponse(Order order) =>
        new(order.OrderId, order.ProductId, order.ProductName, order.Quantity, order.UnitPrice, order.Total, order.CreatedAt);

    private static ValidateOrderResponse Invalid(IReadOnlyList<string> errors) =>
        new(false, errors, null, null, null);
}
