namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbGetCardChangeUseT
{
	public ESystemVarName Type { get; set; }

	public TVarRefUnion Card { get; set; }

	public IBvbGetCardChangeUseT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Card = null;
	}
}
