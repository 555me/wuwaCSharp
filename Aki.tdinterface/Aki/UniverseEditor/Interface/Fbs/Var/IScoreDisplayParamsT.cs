namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IScoreDisplayParamsT
{
	public EScoreDisplayDataSource Type { get; set; }

	public IScoreDisplayParamsT()
	{
		Type = EScoreDisplayDataSource.Var;
	}
}
