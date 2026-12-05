namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartMissJudgeT
{
	public int Probability { get; set; }

	public int Range { get; set; }

	public IDartMissJudgeT()
	{
		Probability = 0;
		Range = 0;
	}
}
