namespace CSharpScript.Utils;

public class NumberNode : IAstNode, INumberNode
{
	public EAstNodeType NodeType { get; set; }

	public TFormulaValue Value { get; set; }
}
