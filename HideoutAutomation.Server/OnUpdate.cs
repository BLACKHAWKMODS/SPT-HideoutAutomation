using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Servers;
using System.Threading;
using System.Threading.Tasks;

namespace HideoutAutomation.Server
{
    [Injectable(TypePriority = OnUpdateOrder.HideoutCallbacks + 1)]
    public class OnUpdate(ConfigServer configServer, SaveServer saveServer, HideoutAutomationService hideoutAutomationService) : IOnUpdate
    {
        protected readonly HideoutConfig HideoutConfig = configServer.GetConfig<HideoutConfig>();

        Task<bool> IOnUpdate.OnUpdateAsync(long secondsSinceLastRun, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (secondsSinceLastRun < HideoutConfig.RunIntervalSeconds)
                return Task.FromResult(false);

            foreach (var (sessionId, profile) in saveServer.GetProfiles())
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Keep legacy queue migration for existing player profiles.
                hideoutAutomationService.MoveOldtoNewQueue(sessionId, profile.CharacterData?.PmcData);
                hideoutAutomationService.UpdateProductionQueue(sessionId, profile.CharacterData?.PmcData);
            }

            return Task.FromResult(true);
        }
    }
}
