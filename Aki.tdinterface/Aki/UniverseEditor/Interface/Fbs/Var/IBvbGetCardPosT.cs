namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbGetCardPosT
{
	public ESystemVarName Type { get; set; }

	public TVarRefUnion Card { get; set; }

	public IBvbGetCardPosT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Card = null;
	}
}
