using EFT;
using EFT.Hideout;
#nullable enable

using HideoutAutomation.Helpers;
using System.Linq;

namespace HideoutAutomation.Extensions
{
    internal static class HideoutRepresentationExtensions
    {
        public static bool StartProducing(this HideoutRepresentation hideoutClass, BaseHideoutScheme scheme)
        {
            string schemeId = scheme._id;
            if (schemeId == null)
                return false;
            if (Globals.Debug)
                LogHelper.LogInfoWithNotification($"TryStartProducing {schemeId}.");
            var areaData = hideoutClass.AreaDatas.FirstOrDefault(data => (int)data.Template.Type == scheme.areaType);
            if (areaData == null)
                return false;

            var producers = hideoutClass.ProductionController.GetAreaProducers(areaData);
            foreach (var producer in producers)
                if (producer.Schemes.ContainsKey(schemeId))
                {
                    var producingItem = scheme.GetProducingItem(producer.ProductionSpeedCoefficient, producer.ReductionCoefficient);
                    if (producingItem != null && producingItem.SchemeId != null)
                    {
                        producer.StartProducing(scheme);
                        if (Globals.Debug)
                            LogHelper.LogInfoWithNotification($"StartProducing {schemeId} {scheme.productionTime}.");
                        return true;
                    }
                }
            if (Globals.Debug)
                LogHelper.LogErrorWithNotification($"StartProducing {schemeId} failed.");
            return false;
        }
    }
}