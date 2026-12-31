using HideoutAutomation.Server.Models;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Utils;

namespace HideoutAutomation.Server
{
    // SPT 5 requires typed router request models to implement IRequestData.
    // The inherited EFT request model contains the original JSON properties.
    public record HideoutAutomationStackRequestData : HideoutSingleProductionStartRequestData, IRequestData;

    [Injectable]
    public class HideoutAutomationRouter(JsonUtil jsonUtil, HideoutAutomationService automationService) : StaticRouter(jsonUtil, [
        new RouteAction("/hideoutautomation/State",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.GetState(sessionId))!),
        new RouteAction<HideoutAutomationStackRequestData>("/hideoutautomation/Stack",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.Stack(sessionId, requestData))!),
        new RouteAction<UnstackProductionRequestData>("/hideoutautomation/Unstack",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.Unstack(sessionId, requestData))!),
        new RouteAction<NextProductionRequestData>("/hideoutautomation/StartFromStack",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.StartFromStack(sessionId, requestData))!),
        new RouteAction<FindItemsRequestData>("/hideoutautomation/CanFindAllItems",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.CanFindAllItems(sessionId, requestData))!),
        new RouteAction<FindProductionRequestData>("/hideoutautomation/CanFindProduction",
            async (url, requestData, sessionId, output, cancellationToken) =>
                jsonUtil.Serialize(await automationService.CanFindProduction(sessionId, requestData))!)
    ])
    {
    }
}
