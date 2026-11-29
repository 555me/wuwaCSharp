namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMapThemedActivityReachRankT
{
	public EAccessQuestCondition Type { get; set; }

	public int TargetRank { get; set; }

	public IMapThemedActivityReachRankT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		TargetRank = 0;
	}
}
