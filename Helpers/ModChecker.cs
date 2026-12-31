using BepInEx.Bootstrap;
#if SPT50
using BepInEx.Unity.IL2CPP;
#endif

namespace HideoutAutomation.Helpers
{
    internal class ModChecker
    {
        internal static bool IsModLoaded(string modKey)
        {
#if SPT50
            return IL2CPPChainloader.Instance.Plugins.ContainsKey(modKey);
#else
            return Chainloader.PluginInfos.ContainsKey(modKey);
#endif
        }
    }
}
