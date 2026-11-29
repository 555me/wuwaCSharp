using System.Collections.Generic;

internal sealed record DiceGameTipsOpenData(IReadOnlyList<DiceGameTipItem> Items, int SelectedIndex);
