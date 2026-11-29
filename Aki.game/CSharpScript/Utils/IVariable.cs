namespace CSharpScript.Utils;

public interface IVariable
{
	EVariableType Type { get; set; }

	TFormulaValue Value { get; set; }
}
