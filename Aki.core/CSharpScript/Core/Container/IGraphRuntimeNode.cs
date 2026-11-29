using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public interface IGraphRuntimeNode<TVec>
{
	int Id { get; set; }

	TVec Location { get; set; }

	HashSet<int> OutNeighbors { get; set; }

	HashSet<int> Neighbors { get; set; }
}
