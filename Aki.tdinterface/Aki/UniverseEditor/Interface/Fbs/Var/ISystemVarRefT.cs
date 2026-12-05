namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISystemVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public TSystemVarUnion Var { get; set; }

	public ISystemVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
		Var = null;
	}
}
