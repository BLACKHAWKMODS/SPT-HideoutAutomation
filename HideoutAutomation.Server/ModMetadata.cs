using SPTarkov.Server.Core.Models.Spt.Mod;
using System.Collections.Generic;

namespace HideoutAutomation.Server
{
    // SPT 5 uses IModMetadata. AbstractModMetadata and IsBundleMod are no longer part of this contract.
    public record ModMetadata : IModMetadata
    {
        public string ModGuid { get; init; } = "com.KnotScripts.HideoutAutomation";
        public string Name { get; init; } = "HideoutAutomation";
        public string Author { get; init; } = "KnotScripts";
        public List<string>? Contributors { get; init; }
        public SemanticVersioning.Version Version { get; init; } = new("1.4.0");
        public SemanticVersioning.Range SptVersion { get; init; } = new(">=5.0.1 <5.1.0");
        public bool HasPrepatcher { get; init; } = false;
        public List<string>? Incompatibilities { get; init; }
        public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
        public string? Url { get; init; } = "https://github.com/BLACKHAWKMODS/SPT-HideoutAutomation";
        public string License { get; init; } = "MIT";
    }
}
