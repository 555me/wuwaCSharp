using System;

internal sealed record DiceGameWeatherCollectData(int Id, string NameKey, string Icon, bool Unlocked, bool IsSelected, Action<int> OnSelect, int ActivityId);
