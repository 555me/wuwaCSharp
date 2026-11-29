namespace CSharpScript.Utils;

public class Variable : IVariable
{
	public EVariableType Type { get; set; }

	public TFormulaValue Value { get; set; }
}
