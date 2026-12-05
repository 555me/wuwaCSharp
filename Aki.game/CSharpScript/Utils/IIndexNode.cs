namespace CSharpScript.Utils;

public interface IIndexNode
{
	EAstNodeType NodeType { get; set; }

	IAstNode Value { get; set; }

	IAstNode Index { get; set; }
}
