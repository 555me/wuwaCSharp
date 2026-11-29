namespace CSharpScript.Utils;

public class UnaryOperatorNode : IAstNode, IUnaryOperatorNode
{
	public EAstNodeType NodeType { get; set; }

	public string Operator { get; set; }

	public IAstNode[] Args { get; set; }
}
