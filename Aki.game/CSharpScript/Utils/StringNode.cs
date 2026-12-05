namespace CSharpScript.Utils;

public class StringNode : IAstNode, IStringNode
{
	public EAstNodeType NodeType { get; set; }

	public string Value { get; set; }
}
