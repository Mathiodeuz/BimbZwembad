namespace Zwemclub.Services.ActieveTrainerContext
{
    public interface IActieveTrainerContext
    {
        Task<ActieveTrainerInfo?> GetAsync();
    }

    public class ActieveTrainerInfo
    {
        public string ActingUserId { get; set; } = string.Empty;
        public string TrainerId { get; set; } = string.Empty;
        public bool IsImpersonating { get; set; }
    }
}
