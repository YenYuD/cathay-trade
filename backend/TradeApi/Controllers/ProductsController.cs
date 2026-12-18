using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeApi.Contracts;
using TradeApi.Services;

namespace TradeApi.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductStore _products;

    public ProductsController(ProductStore products)
    {
        _products = products;
    }

    [HttpGet]
    public IEnumerable<ProductResponse> GetAll() =>
        _products.GetAll().Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Stock, p.MaxPerOrder));
}
