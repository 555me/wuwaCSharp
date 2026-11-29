namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbCustomSystemVarIntT
{
	public ESystemVarName Type { get; set; }

	public string VarName { get; set; }

	public string VarParams { get; set; }

	public IBvbCustomSystemVarIntT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		VarName = null;
		VarParams = null;
	}
}
