namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISystemVarDefineT
{
	public string Name { get; set; }

	public string Type { get; set; }

	public ESystemModuleName ModuleName { get; set; }

	public string CnName { get; set; }

	public bool Readonly { get; set; }

	public bool HasArgs { get; set; }

	public ISystemVarDefineT()
	{
		Name = null;
		Type = null;
		ModuleName = ESystemModuleName.Common;
		CnName = null;
		Readonly = false;
		HasArgs = false;
	}
}
