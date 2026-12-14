namespace Zwemclub.Services.WedstrijdInschrijvingService
{
    public interface IWedstrijdInschrijvingService
    {
        Task RegistreerZwemmersAsync(
            string trainerId,
            int wedstrijdReeksId,
            IEnumerable<string> zwemmerIds);

        Task BevestigInschrijvingAsync(
            string trainerId,
            int inschrijvingId);

        Task AnnuleerInschrijvingAsync(
            string trainerId,
            int inschrijvingId,
            string reden);
    }
}
