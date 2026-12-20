using System;

internal sealed record DiceGameBadgeSelectParam(int ActivityId, int EquippedCoreBadgeId, Action<int> OnConfirm, Action<int>? OnQuickBuild, Action OnClose);
