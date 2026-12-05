namespace CSharpScript.Core.Container;

public class GraphRuntimeEdge : IGraphRuntimeEdge
{
	public required int Id { get; set; }

	public required int From { get; set; }

	public required int To { get; set; }
}
