using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public interface IComponent
{
	Dictionary<int, int> Degree { get; set; }

	Dictionary<int, List<IAdjItem>> Adj { get; set; }

	int EdgeCount { get; set; }
}
