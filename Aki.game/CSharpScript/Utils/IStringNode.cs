namespace CSharpScript.Utils;

public interface IStringNode
{
	EAstNodeType NodeType { get; set; }

	string Value { get; set; }
}
