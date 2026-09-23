using HarmonyLib;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Utils;
using System.Linq;
using System.Reflection;

namespace HideoutAutomation.Server.Patches
{
    [Injectable]
    public class UpgradeComplete : AbstractPatch
    {
        private static HideoutTable _hideoutTable = default!;
        private static HttpResponseUtil _httpResponseUtil = default!;
        private static ISptLogger<UpgradeComplete> _logger = default!;
        private static ServerLocalisationService _serverLocalisationService = default!;

        public UpgradeComplete(
            HideoutTable hideoutTable,
            HttpResponseUtil httpResponseUtil,
            ISptLogger<UpgradeComplete> logger,
            ServerLocalisationService serverLocalisationService)
        {
            _hideoutTable = hideoutTable;
            _httpResponseUtil = httpResponseUtil;
            _logger = logger;
            _serverLocalisationService = serverLocalisationService;
        }

        [PatchPrefix]
        public static bool PatchPrefix(PmcData pmcData, HideoutUpgradeCompleteRequestData request, MongoId sessionID, ItemEventRouterResponse output)
        {
            var profileHideoutArea = pmcData.Hideout?.Areas?.FirstOrDefault(area => area.Type == request.AreaType);
            if (profileHideoutArea is null)
            {
                _logger.Error(_serverLocalisationService.GetText("hideout-unable_to_find_area", request.AreaType));
                _httpResponseUtil.AppendErrorToOutput(output);
                return false;
            }

            var hideoutData = _hideoutTable.Areas.FirstOrDefault(area => area.Type == profileHideoutArea.Type);
            if (hideoutData is null)
            {
                _logger.Error(_serverLocalisationService.GetText("hideout-unable_to_find_area_in_database", request.AreaType));
                _httpResponseUtil.AppendErrorToOutput(output);
                return false;
            }

            int? level = profileHideoutArea.Level;
            if (level is null)
            {
                _logger.Error("Stage level is null.");
                _httpResponseUtil.AppendErrorToOutput(output);
                return false;
            }

            level++;
            string levelString = level.Value.ToString();
            Stage? hideoutStage = null;
            if (hideoutData.Stages?.TryGetValue(levelString, out hideoutStage) == false)
            {
                _logger.Error($"Stage level: {level} not found for area: {request.AreaType}");
                return false;
            }

            var constructionTime = hideoutStage?.ConstructionTime ?? 0;
            if (profileHideoutArea.Constructing == false && constructionTime > 0)
            {
                _logger.Error($"Area: {request.AreaType} not constructing.");
                _httpResponseUtil.AppendErrorToOutput(output);
                return false;
            }

            return true;
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), nameof(HideoutController.UpgradeComplete));
        }
    }
}
