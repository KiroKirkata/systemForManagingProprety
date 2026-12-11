using Condominium.Services.Votings;

namespace Condominium.Web.Infrastructure;

// Background job: every minute closes votings whose deadline has passed and computes the result.
public class VotingClosingService(IServiceScopeFactory scopes, ILogger<VotingClosingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                var closed = await scope.ServiceProvider.GetRequiredService<IVotingService>().CloseExpiredAsync();
                if (closed > 0) logger.LogInformation("Closed {Count} expired votings.", closed);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Closing expired votings failed.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
