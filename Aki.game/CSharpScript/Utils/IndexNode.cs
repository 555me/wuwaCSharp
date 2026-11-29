namespace CSharpScript.Utils;

public class IndexNode : IAstNode, IIndexNode
{
	public EAstNodeType NodeType { get; set; }

	public IAstNode Value { get; set; }

	public IAstNode Index { get; set; }
}
