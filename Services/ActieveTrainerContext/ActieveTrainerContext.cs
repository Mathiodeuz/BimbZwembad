using Microsoft.AspNetCore.Identity;
using Zwemclub.Models;

namespace Zwemclub.Services.ActieveTrainerContext
{
    public class ActieveTrainerContext(
        IHttpContextAccessor httpContextAccessor,
        UserManager<CustomUser> userManager) : IActieveTrainerContext
    {
        private const string SessionKey = "ActieveTrainerId";

        public async Task<ActieveTrainerInfo?> GetAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;

            if (httpContext?.User.Identity?.IsAuthenticated != true)
                return null;

            var actingUserId = userManager.GetUserId(httpContext.User);

            if (string.IsNullOrWhiteSpace(actingUserId))
                return null;

            var actingUser = await userManager.FindByIdAsync(actingUserId);

            if (actingUser == null ||
                !actingUser.IsActief ||
                actingUser.IsVerwijderd == true)
            {
                return null;
            }

            // Een echte trainer gebruikt zijn eigen traineraccount.
            if (httpContext.User.IsInRole("Trainer"))
            {
                return new ActieveTrainerInfo
                {
                    ActingUserId = actingUserId,
                    TrainerId = actingUserId,
                    IsImpersonating = false
                };
            }

            // Alleen een voorzitter mag een trainer impersoneren.
            if (!httpContext.User.IsInRole("Voorzitter"))
                return null;

            var trainerId = httpContext.Session.GetString(SessionKey);

            if (string.IsNullOrWhiteSpace(trainerId))
                return null;

            var trainer = await userManager.FindByIdAsync(trainerId);

            if (trainer == null ||
                !trainer.IsActief ||
                trainer.IsVerwijderd == true ||
                !await userManager.IsInRoleAsync(trainer, "Trainer"))
            {
                httpContext.Session.Remove(SessionKey);
                return null;
            }

            return new ActieveTrainerInfo
            {
                ActingUserId = actingUserId,
                TrainerId = trainerId,
                IsImpersonating = true
            };
        }
    }
}