using System;

internal readonly record struct DiceGameAssemblyLoadoutData(int Index, DiceGameLoadoutSnapshot? Loadout, bool Selected, bool InUse, bool Pending, Action<int> OnSelect, int ActivityId = 0, int RankLevel = 0);
