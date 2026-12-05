namespace CSharpScript.Utils;

public interface IParenthesizedExpressionNode
{
	EAstNodeType NodeType { get; set; }

	IAstNode Value { get; set; }
}
