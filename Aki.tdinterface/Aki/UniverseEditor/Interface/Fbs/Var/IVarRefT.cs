namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public IVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
	}
}
