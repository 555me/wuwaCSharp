namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IScoreDisplayParamsVarT
{
	public EScoreDisplayDataSource Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IScoreDisplayParamsVarT()
	{
		Type = EScoreDisplayDataSource.Var;
		Var = null;
	}
}
