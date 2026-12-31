using HideoutAutomation.Server.Patches;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using System.Threading;
using System.Threading.Tasks;

namespace HideoutAutomation.Server
{
    [Injectable(TypePriority = OnLoadOrder.PreSptModLoader)]
    public class OnLoad() : IOnLoad
    {
        Task IOnLoad.OnLoadAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            new GameStart().Enable();
            new HandleRecipe().Enable();
            new MoveItem().Enable();
            new SingleProductionStart().Enable();
            new UnstackRewardIntoValidSize().Enable();
            new UpgradeComplete().Enable();

            return Task.CompletedTask;
        }
    }
}
