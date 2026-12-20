using Zwemclub.Services.KindLeeftijdMeldingService;

public class KindLeeftijdWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<KindLeeftijdWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<IKindLeeftijdMeldingService>();

                await service.VerwerkZestienJaarMeldingenAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fout bij verwerken van 16-jaarmeldingen.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
