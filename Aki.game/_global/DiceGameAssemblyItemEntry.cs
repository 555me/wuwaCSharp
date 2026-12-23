using System;

internal readonly record struct DiceGameAssemblyItemEntry(EDiceGameAssemblyItemType Type, int Id, int EquippedCount, int OwnedCount, bool Recommended, DiceGameLoadoutDraft Draft, Action<EDiceGameAssemblyItemType, int> OnAdd, Action<EDiceGameAssemblyItemType, int> OnRemove, Action<EDiceGameAssemblyItemType, int> OnShowTips, Action<EDiceGameAssemblyItemType, int> OnHideTips, bool Interactive = true, bool ReadOnly = false, bool Opponent = false, int CopyIndex = 0, bool Disabled = false, bool ShowEquippedCount = true, int ActivityId = 0, int CoreBadgeLevel = 0);
