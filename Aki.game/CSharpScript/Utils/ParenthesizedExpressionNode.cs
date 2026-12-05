namespace CSharpScript.Utils;

public class ParenthesizedExpressionNode : IAstNode, IParenthesizedExpressionNode
{
	public EAstNodeType NodeType { get; set; }

	public IAstNode Value { get; set; }
}
