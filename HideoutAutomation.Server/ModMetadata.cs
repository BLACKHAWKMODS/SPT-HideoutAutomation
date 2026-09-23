using SemRange = SemanticVersioning.Range;
using SemVersion = SemanticVersioning.Version;
using SPTarkov.Server.Core.Models.Spt.Mod;
using System.Collections.Generic;

namespace HideoutAutomation.Server
{
    public sealed record ModMetadata : IModMetadata
    {
        public string ModGuid { get; init; } = "com.KnotScripts.HideoutAutomation";
        public string Name { get; init; } = "HideoutAutomation";
        public string Author { get; init; } = "KnotScripts";
        public List<string> Contributors { get; init; } = [];
        public SemVersion Version { get; init; } = new(typeof(ModMetadata).Assembly.GetName().Version?.ToString(3) ?? "1.3.0");
        public SemRange SptVersion { get; init; } = new("~4.1.6");
        public bool HasPrepatcher { get; init; } = false;
        public List<string> Incompatibilities { get; init; } = [];
        public Dictionary<string, SemRange> ModDependencies { get; init; } = [];
        public string Url { get; init; } = "https://github.com/PMouse23/SPT-HideoutAutomation";
        public string License { get; init; } = "MIT";
    }
}
