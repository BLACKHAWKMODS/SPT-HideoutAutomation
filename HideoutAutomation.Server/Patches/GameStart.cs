using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;
using System.Linq;
using System.Reflection;

namespace HideoutAutomation.Server.Patches
{
    [Injectable]
    public class GameStart : AbstractPatch
    {
        private static HideoutAutomationService _automationService = default!;
        private static ProfileHelper _profileHelper = default!;
        private static HideoutTable _hideoutTable = default!;

        public GameStart(HideoutAutomationService automationService, ProfileHelper profileHelper, HideoutTable hideoutTable)
        {
            _automationService = automationService;
            _profileHelper = profileHelper;
            _hideoutTable = hideoutTable;
        }

        [PatchPostfix]
        public static void PatchPostfix(MongoId sessionId)
        {
            _automationService.StartFromStack(sessionId);

            // HACK Fix player profile
            var pmcData = _profileHelper.GetPmcProfile(sessionId);
            if (pmcData == null)
                return;
            var areas = pmcData.Hideout?.Areas;
            if (areas == null)
                return;

            foreach (var profileHideoutArea in areas)
            {
                var hideoutData = _hideoutTable.Areas.FirstOrDefault(area => area.Type == profileHideoutArea.Type);
                if (hideoutData == null)
                    continue;
                int? level = profileHideoutArea.Level;
                if (level == null)
                    continue;
                int maxLevel = hideoutData.Stages?.Max(stage => int.TryParse(stage.Key, out int stageLevel) ? stageLevel : 0) ?? 0;
                if (level > maxLevel)
                    profileHideoutArea.Level = maxLevel;
            }
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameController), nameof(GameController.GameStart));
        }
    }
}
