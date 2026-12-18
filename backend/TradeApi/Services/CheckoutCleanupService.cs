namespace TradeApi.Services;

public class CheckoutCleanupService : BackgroundService
{
    private readonly CheckoutStore _checkouts;

    public CheckoutCleanupService(CheckoutStore checkouts)
    {
        _checkouts = checkouts;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(60));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            _checkouts.RemoveExpired(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(10));
        }
    }
}
