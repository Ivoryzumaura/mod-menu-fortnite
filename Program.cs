using System;
using System.Collections.Generic;
using System.Linq;

namespace modmenufortnite;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "fh2k-3603bd";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// xbq3-e38c
# qpf245
