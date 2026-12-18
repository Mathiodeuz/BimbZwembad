namespace Zwemclub.Services.EmailQueueService
{
    public interface IEmailQueueService
    {
        Task VerwerkWachtrijAsync();
    }
}
