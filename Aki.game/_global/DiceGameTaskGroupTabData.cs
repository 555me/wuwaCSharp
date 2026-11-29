using System;

internal readonly record struct DiceGameTaskGroupTabData(int GroupId, string Title, bool HasRedDot, Action<int> OnSelect);
