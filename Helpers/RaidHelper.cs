using Comfort.Common;
using EFT;

namespace HideoutAutomation.Helpers
{
    internal static class RaidHelper
    {
        internal static bool HasRaidLoaded()
        {
            AbstractGame? game = Singleton<AbstractGame>.Instance;
            return game?.GameTimer != null
                && game.GameType != EGameType.Hideout;
        }
    }
}