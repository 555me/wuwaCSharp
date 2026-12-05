using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class GraphRuntimeNode<TVec> : IGraphRuntimeNode<TVec>
{
	public required int Id { get; set; }

	public required TVec Location { get; set; }

	public required HashSet<int> OutNeighbors { get; set; }

	public required HashSet<int> Neighbors { get; set; }
}
