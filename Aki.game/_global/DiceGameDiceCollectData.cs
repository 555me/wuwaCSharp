using System;

internal readonly record struct DiceGameDiceCollectData(int Id, string NameKey, bool Unlocked, int Count, bool IsSelected, Action<int>? OnSelect, DiceGameCollectItemKind Kind = DiceGameCollectItemKind.Dice, int ActivityId = 0);
