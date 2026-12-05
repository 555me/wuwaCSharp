namespace CSharpScript.Utils;

public interface IArrayNode
{
	EAstNodeType NodeType { get; set; }

	IAstNode[] Value { get; set; }
}
