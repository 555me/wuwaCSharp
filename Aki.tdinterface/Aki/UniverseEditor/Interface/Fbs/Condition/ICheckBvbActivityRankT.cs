namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckBvbActivityRankT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Rank { get; set; }

	public ICheckBvbActivityRankT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Rank = 0;
	}
}
