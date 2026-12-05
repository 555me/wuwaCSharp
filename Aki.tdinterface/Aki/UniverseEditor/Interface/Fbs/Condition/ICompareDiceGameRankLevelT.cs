namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareDiceGameRankLevelT
{
	public ECondition Type { get; set; }

	public int ActivityId { get; set; }

	public ECompare Compare { get; set; }

	public int Rank { get; set; }

	public ICompareDiceGameRankLevelT()
	{
		Type = ECondition.CompareVar;
		ActivityId = 0;
		Compare = ECompare.Eq;
		Rank = 0;
	}
}
