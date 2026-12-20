using System;

internal readonly record struct DiceGameBadgeCollectData(int Id, string NameKey, string DescKey, bool Unlocked, bool IsCore, int Level, bool IsSelected, Action<int>? OnSelect, int ActivityId = 0);
