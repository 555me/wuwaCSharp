namespace CSharpScript.Utils;

public interface IBooleanNode
{
	EAstNodeType NodeType { get; set; }

	bool Value { get; set; }
}
