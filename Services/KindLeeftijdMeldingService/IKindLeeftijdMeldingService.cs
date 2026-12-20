namespace Zwemclub.Services.KindLeeftijdMeldingService
{
    public interface IKindLeeftijdMeldingService
    {
        Task VerwerkZestienJaarMeldingenAsync(CancellationToken cancellationToken = default);
    }
}
