using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Servers;
using System.Threading;
using System.Threading.Tasks;

namespace HideoutAutomation.Server
{
    [Injectable(TypePriority = OnLoadOrder.SaveCallbacks)]
    public sealed class OnUpdate(HideoutConfig hideoutConfig, SaveServer saveServer, HideoutAutomationService hideoutAutomationService) : IOnUpdate
    {
        public Task<bool> OnUpdateAsync(long secondsSinceLastRun, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (secondsSinceLastRun < hideoutConfig.RunIntervalSeconds)
                return Task.FromResult(false);

            foreach (var (sessionId, profile) in saveServer.GetProfiles())
            {
                cancellationToken.ThrowIfCancellationRequested();
                hideoutAutomationService.MoveOldtoNewQueue(sessionId, profile.CharacterData?.PmcData);
                hideoutAutomationService.UpdateProductionQueue(sessionId, profile.CharacterData?.PmcData);
            }

            return Task.FromResult(true);
        }
    }
}
