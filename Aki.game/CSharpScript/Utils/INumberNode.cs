namespace CSharpScript.Utils;

public interface INumberNode
{
	EAstNodeType NodeType { get; set; }

	TFormulaValue Value { get; set; }
}
