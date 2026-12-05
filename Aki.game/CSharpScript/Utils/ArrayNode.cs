namespace CSharpScript.Utils;

public class ArrayNode : IAstNode, IArrayNode
{
	public EAstNodeType NodeType { get; set; }

	public IAstNode[] Value { get; set; }
}
