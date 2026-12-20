using System;

internal readonly record struct DiceGameEntryRewardData(TItem Item, bool Received, string ChallengeName, Action? OnClick = null);
