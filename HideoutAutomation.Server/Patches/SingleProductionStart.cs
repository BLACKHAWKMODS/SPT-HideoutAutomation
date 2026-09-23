using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using System.Reflection;

namespace HideoutAutomation.Server.Patches
{
    [Injectable]
    public class SingleProductionStart : AbstractPatch
    {
        private static HideoutAutomationService _automationService = default!;

        public SingleProductionStart(HideoutAutomationService automationService)
        {
            _automationService = automationService;
        }

        [PatchPrefix]
        public static bool PatchPrefix(PmcData pmcData, HideoutSingleProductionStartRequestData request, MongoId sessionID)
        {
            bool shouldStack = _automationService.ShouldStack(sessionID, pmcData, request);
            if (shouldStack)
            {
                _automationService.Stack(sessionID, request);
                return false;
            }
            return true;
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.SingleProductionStart));
        }
    }
}
