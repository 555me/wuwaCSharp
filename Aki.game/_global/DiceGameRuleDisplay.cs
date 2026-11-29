using System.Collections.Generic;

internal sealed record DiceGameRuleDisplay(IReadOnlyList<int> Points, int Score, bool Available, EDiceGameRuleShowType ShowType, string DicePointNameKey, string PointNameKey);
