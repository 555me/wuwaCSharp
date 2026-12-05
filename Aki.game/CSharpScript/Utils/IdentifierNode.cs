namespace CSharpScript.Utils;

public class IdentifierNode : IAstNode, IIdentifierNode
{
	public EAstNodeType NodeType { get; set; }

	public string Value { get; set; }
}
