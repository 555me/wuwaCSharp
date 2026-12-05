using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class Component : IComponent
{
	public required Dictionary<int, int> Degree { get; set; }

	public required Dictionary<int, List<IAdjItem>> Adj { get; set; }

	public required int EdgeCount { get; set; }
}
