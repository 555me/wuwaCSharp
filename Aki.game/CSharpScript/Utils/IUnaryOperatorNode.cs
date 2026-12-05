namespace CSharpScript.Utils;

public interface IUnaryOperatorNode
{
	EAstNodeType NodeType { get; set; }

	string Operator { get; set; }

	IAstNode[] Args { get; set; }
}
