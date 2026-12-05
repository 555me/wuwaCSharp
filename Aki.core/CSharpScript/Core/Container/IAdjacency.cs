using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public interface IAdjacency
{
	Dictionary<int, int> Degree { get; set; }

	Dictionary<int, List<IAdjItem>> Adj { get; set; }

	List<int> NodeIds { get; set; }
}
