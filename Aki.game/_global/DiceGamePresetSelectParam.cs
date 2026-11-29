using System;

internal sealed record DiceGamePresetSelectParam(int ActivityId, int SelectedPresetId, Action<int> OnPreview, Action<int> OnConfirm, Action OnClose);
