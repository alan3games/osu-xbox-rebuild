using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using osu.Game.Beatmaps;

namespace UwpOsu;

internal static class V13JsonCompatibility
{
    [ModuleInitializer]
    [DynamicDependency(
        DynamicallyAccessedMemberTypes.All,
        typeof(List<BeatmapSetOnlineNomination>))]
    public static void Initialize()
    {
        var nominations =
            new List<BeatmapSetOnlineNomination>();

        nominations.Add(default);
        nominations.ToArray();
        nominations.Clear();
    }
}
