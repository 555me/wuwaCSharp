using System;

internal readonly record struct DiceGamePresetChoiceData(int PresetId, DiceGameLoadoutSnapshot Loadout, bool Selected, bool Locked, int OwnedItemCount, int TotalItemCount, Action<int> OnPreview, int BadgeSlots, string? LockedCoreName = null, int ActivityId = 0);
