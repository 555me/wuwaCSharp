namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbGetBoardCardT
{
	public ESystemVarName Type { get; set; }

	public IBvbCardFilterGroupT Condition { get; set; }

	public IBvbGetBoardCardT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Condition = null;
	}
}
