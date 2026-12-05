namespace CSharpScript.Utils;

public interface IBinaryOperatorNode
{
	EAstNodeType NodeType { get; set; }

	string Operator { get; set; }

	IAstNode[] Args { get; set; }
}
