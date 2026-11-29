namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartStrategyConfigT
{
	public IDartThrowStrategyT ThrowStrategy { get; set; }

	public IDartHitJudgeT HitJudge { get; set; }

	public IDartStrategyConfigT()
	{
		ThrowStrategy = null;
		HitJudge = null;
	}
}
