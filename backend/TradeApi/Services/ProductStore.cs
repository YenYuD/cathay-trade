using TradeApi.Models;

namespace TradeApi.Services;

public class ProductStore
{
    private readonly List<Product> _products =
    [
        new() { Id = "early-bird", Name = "2027 投資趨勢論壇｜早鳥票", Price = 450, Stock = 50, MaxPerOrder = 2 },
        new() { Id = "general", Name = "2027 投資趨勢論壇｜一般票", Price = 600, Stock = 200, MaxPerOrder = 4 },
        new() { Id = "vip", Name = "2027 投資趨勢論壇｜VIP 票（含講者交流）", Price = 2000, Stock = 5, MaxPerOrder = 1 },
        new() { Id = "online", Name = "2027 投資趨勢論壇｜線上直播 + 簡報", Price = 300, Stock = 500, MaxPerOrder = 1 }
    ];

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? Find(string id) => _products.FirstOrDefault(p => p.Id == id);
}
