namespace CSharpScript.Utils;

public class BooleanNode : IAstNode, IBooleanNode
{
	public EAstNodeType NodeType { get; set; }

	public bool Value { get; set; }
}
