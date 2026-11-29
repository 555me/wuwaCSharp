namespace CSharpScript.Core.Container;

public interface ISequence
{
	int Node { get; set; }

	int? ArrivedByEdgeId { get; set; }
}
