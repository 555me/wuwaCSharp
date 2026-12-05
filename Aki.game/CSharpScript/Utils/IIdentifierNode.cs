namespace CSharpScript.Utils;

public interface IIdentifierNode
{
	EAstNodeType NodeType { get; set; }

	string Value { get; set; }
}
