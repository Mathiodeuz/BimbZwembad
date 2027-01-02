namespace Zwemclub.Services.TrainerMeldingService
{
    public class VrijdagTrainerMeldingBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<VrijdagTrainerMeldingBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var wachttijd = BerekenWachttijdTotVolgendeVrijdag();

                    await Task.Delay(wachttijd, stoppingToken);

                    if (stoppingToken.IsCancellationRequested)
                        break;

                    using var scope = scopeFactory.CreateScope();

                    var trainerMeldingService = scope.ServiceProvider
                        .GetRequiredService<ITrainerMeldingService>();

                    await trainerMeldingService
                        .VerstuurWekelijksOverzichtNietGekoppeldeZwemmersAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Fout tijdens het versturen van het wekelijkse overzicht naar trainers.");
                }
            }
        }



        private static TimeSpan BerekenWachttijdTotVolgendeVrijdag()
        {
            var nu = DateTime.Now;
            var doelTijd = new TimeOnly(8, 0);

            var vandaag = DateOnly.FromDateTime(nu);

            var dagenTotVrijdag =
                ((int)DayOfWeek.Friday - (int)nu.DayOfWeek + 7) % 7;

            var volgendeUitvoering =
                vandaag.AddDays(dagenTotVrijdag).ToDateTime(doelTijd);

            if (volgendeUitvoering <= nu)
            {
                volgendeUitvoering = volgendeUitvoering.AddDays(7);
            }

            return volgendeUitvoering - nu;
        }
    }
}