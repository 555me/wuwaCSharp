namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarValidateConfigT
{
	public EVar Type { get; set; }

	public IVarValidateConfigT()
	{
		Type = EVar.Boolean;
	}
}
