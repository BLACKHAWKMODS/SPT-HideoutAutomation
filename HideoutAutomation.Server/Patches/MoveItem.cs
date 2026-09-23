using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using System.Linq;
using System.Reflection;

namespace HideoutAutomation.Server.Patches
{
    [Injectable]
    public class MoveItem : AbstractPatch
    {
        private static InventoryHelper _inventoryHelper = default!;

        public MoveItem(InventoryHelper inventoryHelper)
        {
            _inventoryHelper = inventoryHelper;
        }

        [PatchPrefix]
        public static bool PatchPrefix(PmcData pmcData, InventoryMoveRequestData moveRequest, MongoId sessionId, ItemEventRouterResponse output)
        {
            if (moveRequest.Item != null)
            {
                var ownerInventoryItems = _inventoryHelper.GetOwnerInventoryItems(moveRequest, moveRequest.Item.Value, sessionId);
                if (ownerInventoryItems.SameInventory.GetValueOrDefault(false))
                {
                    Item? originalItemLocation = ownerInventoryItems.From?.FirstOrDefault(item => item.Id == moveRequest.Item);
                    if (moveRequest.To?.Container == "hideout" && originalItemLocation is null)
                        return false;
                }
            }
            return true;
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InventoryController), nameof(InventoryController.MoveItem));
        }
    }
}
