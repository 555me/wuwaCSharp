using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class Adjacency : IAdjacency
{
	public required Dictionary<int, int> Degree { get; set; }

	public required Dictionary<int, List<IAdjItem>> Adj { get; set; }

	public required List<int> NodeIds { get; set; }
}
