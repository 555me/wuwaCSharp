namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarPrefabValidateConfigT
{
	public EVar Type { get; set; }

	public IVarPrefabValidateConfigT()
	{
		Type = EVar.Boolean;
	}
}
