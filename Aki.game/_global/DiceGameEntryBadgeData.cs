using System;

internal readonly record struct DiceGameEntryBadgeData(int ConfigId, bool Locked, Action<int>? OnClick = null, bool Interactive = true, bool ShowEmptyAdd = true, bool ShowUnused = false, float IconAlpha = 1f);
