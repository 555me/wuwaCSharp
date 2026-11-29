namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarEntityValidateConfigT
{
	public EVar Type { get; set; }

	public IVarEntityValidateConfigT()
	{
		Type = EVar.Boolean;
	}
}
