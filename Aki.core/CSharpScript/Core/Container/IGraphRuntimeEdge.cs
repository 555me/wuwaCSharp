namespace CSharpScript.Core.Container;

public interface IGraphRuntimeEdge
{
	int Id { get; set; }

	int From { get; set; }

	int To { get; set; }
}
