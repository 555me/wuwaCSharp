using System;

internal readonly record struct DiceGameAssemblyTabData(EDiceGameAssemblyItemType Type, string Icon, bool Selected, bool Interactive, Action<EDiceGameAssemblyItemType> OnSelect, bool HasRedDot = false);
