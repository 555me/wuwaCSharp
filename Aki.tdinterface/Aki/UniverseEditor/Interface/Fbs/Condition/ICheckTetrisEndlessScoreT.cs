namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTetrisEndlessScoreT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public ECompare Compare { get; set; }

	public int TargetScore { get; set; }

	public ICheckTetrisEndlessScoreT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		Compare = ECompare.Eq;
		TargetScore = 0;
	}
}
