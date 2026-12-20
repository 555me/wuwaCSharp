using System.Collections.Generic;

internal sealed record DiceGamePointRowData(int Id, IReadOnlyList<int> Points, EDiceGamePointScoreShowType ShowType, int? Score, string ScoreTextKey);
