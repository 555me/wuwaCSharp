using System.Collections.Generic;

internal sealed record DiceGamePointGroupData(int Id, string NameKey, string DescriptionKey, IReadOnlyList<DiceGamePointRowData> Rows);
