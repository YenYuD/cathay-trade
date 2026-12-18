using System.Collections.Concurrent;
using TradeApi.Models;

namespace TradeApi.Services;

public class CheckoutStore
{
    private readonly ConcurrentDictionary<string, Checkout> _checkouts = new();

    public void Add(Checkout checkout) => _checkouts[checkout.Id] = checkout;

    public Checkout? Get(string id) => _checkouts.GetValueOrDefault(id);

    public void RemoveExpired(DateTimeOffset now, TimeSpan grace)
    {
        foreach (var (id, checkout) in _checkouts)
        {
            if (checkout.ExpiresAt + grace < now)
            {
                _checkouts.TryRemove(id, out _);
            }
        }
    }
}
