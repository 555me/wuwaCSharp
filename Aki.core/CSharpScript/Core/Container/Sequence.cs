namespace CSharpScript.Core.Container;

public class Sequence : ISequence
{
	public required int Node { get; set; }

	public int? ArrivedByEdgeId { get; set; }
}
