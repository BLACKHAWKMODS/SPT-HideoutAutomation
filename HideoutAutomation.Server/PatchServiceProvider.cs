using System;

namespace HideoutAutomation.Server
{
    /// <summary>
    /// Exposes the SPT 5 dependency-injection provider to Harmony patch callbacks.
    /// SPT 5 no longer exposes the old static ServiceLocator API.
    /// </summary>
    internal static class PatchServiceProvider
    {
        public static IServiceProvider Provider { get; set; } = null!;
    }
}
