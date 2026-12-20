using System.Collections.Generic;

internal readonly record struct DiceGameAssemblyFilterChoice(int Id, string Name, Dictionary<int, string> Selected);
