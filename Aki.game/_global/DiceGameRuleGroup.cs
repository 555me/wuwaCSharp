using System.Collections.Generic;

internal sealed record DiceGameRuleGroup(int PointsType, string NameKey, IReadOnlyList<DiceGameRuleDisplay> Rows);
