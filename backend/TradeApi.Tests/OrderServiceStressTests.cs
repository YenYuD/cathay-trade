using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using TradeApi.Contracts;
using TradeApi.Services;

namespace TradeApi.Tests;

public class OrderServiceStressTests
{
    [Fact]
    public void Thousand_parallel_orders_for_two_hundred_seats_never_oversell()
    {
        var products = new ProductStore();
        var service = new OrderService(products, new CheckoutStore(), new ConfigurationBuilder().Build());
        var seats = products.Find("general")!.Stock;
        var checkouts = Enumerable.Range(0, 1000)
            .Select(i => (UserId: $"user{i}", CheckoutId: service.Validate($"user{i}", new ValidateOrderRequest("general", 1)).CheckoutId!))
            .ToList();
        var threadCount = Environment.ProcessorCount * 4;
        using var start = new Barrier(threadCount);
        var created = 0;

        var threads = Enumerable.Range(0, threadCount).Select(worker => new Thread(() =>
        {
            start.SignalAndWait();
            for (var i = worker; i < checkouts.Count; i += threadCount)
            {
                var result = service.Place(checkouts[i].UserId, checkouts[i].CheckoutId);
                if (result.Status == StatusCodes.Status201Created)
                {
                    Interlocked.Increment(ref created);
                }
            }
        })).ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());

        Assert.Equal(seats, created);
        Assert.Equal(0, products.Find("general")!.Stock);
    }
}
