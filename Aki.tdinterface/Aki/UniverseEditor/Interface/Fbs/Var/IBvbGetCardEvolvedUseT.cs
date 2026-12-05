namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBvbGetCardEvolvedUseT
{
	public ESystemVarName Type { get; set; }

	public TVarRefUnion Card { get; set; }

	public IBvbGetCardEvolvedUseT()
	{
		Type = ESystemVarName.CommonHotFixVar;
		Card = null;
	}
}
