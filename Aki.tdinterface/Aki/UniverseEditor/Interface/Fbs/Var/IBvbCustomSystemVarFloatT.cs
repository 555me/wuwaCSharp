namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCustomSystemVarFloatT
{
	public ESystemVarName Type { get; set; }

	public string VarName { get; set; }

	public string VarParams { get; set; }

	public IBvbCustomSystemVarFloatT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		VarName = null;
		VarParams = null;
	}
}
