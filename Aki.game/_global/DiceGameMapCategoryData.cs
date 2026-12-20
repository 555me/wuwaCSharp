using System;

internal readonly record struct DiceGameMapCategoryData(int ListId, bool Selected, EDiceGameMapNpcState State, Action OnClick, bool HasRedDot = false);
