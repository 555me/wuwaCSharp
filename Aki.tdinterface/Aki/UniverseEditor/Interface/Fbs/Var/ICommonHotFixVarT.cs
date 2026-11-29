namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ICommonHotFixVarT
{
	public ESystemVarName Type { get; set; }

	public string VarName { get; set; }

	public string VarParams { get; set; }

	public ICommonHotFixVarT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		VarName = null;
		VarParams = null;
	}
}
