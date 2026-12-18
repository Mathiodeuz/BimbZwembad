using Zwemclub.Services.EmailQueueService;

namespace Zwemclub.Services
{
    public class EmailQueueBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<EmailQueueBackgroundService> logger
    ) : BackgroundService
    {
        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            logger.LogInformation(
                "EmailQueueBackgroundService is gestart."
            );

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();

                    var queueService = scope.ServiceProvider
                        .GetRequiredService<IEmailQueueService>();

                    await queueService.VerwerkWachtrijAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Er is een fout opgetreden bij het verwerken van de e-mailwachtrij."
                    );
                }

                await Task.Delay(
                    TimeSpan.FromMinutes(5),
                    stoppingToken
                );
            }
        }
    }
}