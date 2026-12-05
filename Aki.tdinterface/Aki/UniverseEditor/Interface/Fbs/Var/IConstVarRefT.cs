namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IConstVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public TVarValueUnion Value { get; set; }

	public IConstVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
		Value = null;
	}
}
