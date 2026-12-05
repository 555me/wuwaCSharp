namespace CSharpScript.Utils;

public interface IFunctionCallNode
{
	EAstNodeType NodeType { get; set; }

	string Value { get; set; }

	IAstNode[] Args { get; set; }
}
