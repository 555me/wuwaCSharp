namespace CSharpScript.Utils;

public class BinaryOperatorNode : IAstNode, IBinaryOperatorNode
{
	public EAstNodeType NodeType { get; set; }

	public string Operator { get; set; }

	public IAstNode[] Args { get; set; }
}
