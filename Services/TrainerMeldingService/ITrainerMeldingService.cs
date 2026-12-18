namespace Zwemclub.Services.TrainerMeldingService
{
    public interface ITrainerMeldingService
    {
        Task VerstuurWekelijksOverzichtNietGekoppeldeZwemmersAsync(CancellationToken cancellationToken = default);
    }
}
