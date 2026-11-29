using System.Collections.Generic;
using FilterDefine;

internal sealed record DiceGameAssemblyFilterGroupData(FilterDefine.EFilterType FilterType, string Title, IReadOnlyList<DiceGameAssemblyFilterChoice> Items);
