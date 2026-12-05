namespace CSharpScript.Utils;

public class FunctionCallNode : IAstNode, IFunctionCallNode
{
	public EAstNodeType NodeType { get; set; }

	public string Value { get; set; }

	public IAstNode[] Args { get; set; }
}
