using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TradeApi.Contracts;
using TradeApi.Infrastructure;
using TradeApi.Services;

namespace TradeApi.Controllers;

[ApiController]
[Authorize]
[EnableRateLimiting("orders")]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders)
    {
        _orders = orders;
    }

    private string UserId => User.FindFirstValue("sub")!;

    [HttpPost("validate")]
    public ValidateOrderResponse Validate(ValidateOrderRequest request) => _orders.Validate(UserId, request);

    [HttpPost]
    public IActionResult Place(PlaceOrderRequest request)
    {
        var result = _orders.Place(UserId, request.CheckoutId);
        if (result.Order is null)
        {
            return ApiProblem.Create(result.Status, result.Code!, result.Title!);
        }

        return result.Created ? StatusCode(StatusCodes.Status201Created, result.Order) : Ok(result.Order);
    }
}
