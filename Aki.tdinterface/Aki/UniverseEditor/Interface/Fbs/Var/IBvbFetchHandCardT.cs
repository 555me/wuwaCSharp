namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbFetchHandCardT
{
	public ESystemVarName Type { get; set; }

	public IBvbCardFilterGroupT Condition { get; set; }

	public IBvbFetchHandCardT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Condition = null;
	}
}
