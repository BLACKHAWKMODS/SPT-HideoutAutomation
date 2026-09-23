using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils.Cloners;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace HideoutAutomation.Server.Patches
{
    [Injectable]
    public class UnstackRewardIntoValidSize : AbstractPatch
    {
        private static HideoutAutomationService _hideoutAutomationService = default!;
        private static HideoutTable _hideoutTable = default!;
        private static PresetHelper _presetHelper = default!;
        private static ItemHelper _itemHelper = default!;
        private static ICloner _cloner = default!;

        public UnstackRewardIntoValidSize(
            HideoutAutomationService hideoutAutomationService,
            HideoutTable hideoutTable,
            PresetHelper presetHelper,
            ItemHelper itemHelper,
            ICloner cloner)
        {
            _hideoutAutomationService = hideoutAutomationService;
            _hideoutTable = hideoutTable;
            _presetHelper = presetHelper;
            _itemHelper = itemHelper;
            _cloner = cloner;
        }

        [PatchPostfix]
        public static void PatchPostfix(HideoutProduction recipe, List<List<Item>> itemAndChildrenToSendToPlayer, bool rewardIsPreset)
        {
            PmcData? pmcData = HandleRecipe.LastCalledPmcData;
            if (pmcData == null)
                return;

            IEnumerable<MongoId> completedProductions = _hideoutAutomationService.CompletedProductions(pmcData);
            foreach (MongoId recipeId in completedProductions)
            {
                HideoutProduction? extra = _hideoutTable.Production.Recipes?.FirstOrDefault(r => r.Id == recipeId);
                if (extra is HideoutProduction extraRecipe)
                {
                    List<List<Item>> extraItemAndChildrenToSendToPlayer = HandlePresetReward(extraRecipe);
                    bool extraRewardIsPreset = extraItemAndChildrenToSendToPlayer.Any();
                    UnstackRewardIntoValidSize2(extraRecipe, extraItemAndChildrenToSendToPlayer, extraRewardIsPreset);
                    itemAndChildrenToSendToPlayer.AddRange(extraItemAndChildrenToSendToPlayer);
                }
            }
            _hideoutAutomationService.RemoveCompletedProductions(pmcData);
        }

        protected static List<List<Item>> HandlePresetReward(HideoutProduction recipe)
        {
            Preset? defaultPreset = _presetHelper.GetDefaultPreset(recipe.EndProduct);
            if (defaultPreset == null)
                return [];

            List<Item>? presetAndModsClone = _cloner.Clone(defaultPreset.Items)?.ReplaceIDs().ToList();
            presetAndModsClone?.RemapRootItemId();
            return presetAndModsClone != null ? [presetAndModsClone] : [];
        }

        protected static void UnstackRewardIntoValidSize2(HideoutProduction recipe, List<List<Item>> itemAndChildrenToSendToPlayer, bool rewardIsPreset)
        {
            var rewardIsStackable = _itemHelper.IsItemTplStackable(recipe.EndProduct);
            if (rewardIsStackable.GetValueOrDefault(false))
            {
                var rewardToAdd = new Item
                {
                    Id = new MongoId(),
                    Template = recipe.EndProduct,
                    Upd = new Upd { StackObjectsCount = recipe.Count },
                };

                var splitReward = _itemHelper.SplitStackIntoSeparateItems(rewardToAdd);
                itemAndChildrenToSendToPlayer.AddRange(splitReward);
                return;
            }

            if (!rewardIsPreset)
                itemAndChildrenToSendToPlayer.Add([new Item { Id = new MongoId(), Template = recipe.EndProduct }]);

            var countOfItemsToReward = recipe.Count;
            for (var index = 1; index < countOfItemsToReward; index++)
            {
                var firstItemWithChildrenClone = _cloner.Clone(itemAndChildrenToSendToPlayer.FirstOrDefault()).ReplaceIDs().ToList();
                itemAndChildrenToSendToPlayer.AddRange([firstItemWithChildrenClone]);
            }
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutController), "UnstackRewardIntoValidSize");
        }
    }
}
