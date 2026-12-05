namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartHitJudgeT
{
	public IDartPreciseJudgeT Precise { get; set; }

	public IDartScatterJudgeT Scatter { get; set; }

	public IDartMissJudgeT Miss { get; set; }

	public IDartHitJudgeT()
	{
		Precise = null;
		Scatter = null;
		Miss = null;
	}
}
