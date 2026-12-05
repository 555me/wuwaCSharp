namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestPlayerHitStatisticsTypeT
{
	public EPlayerHitStatisticsType Type { get; set; }

	public IQuestPlayerHitStatisticsTypeT()
	{
		Type = EPlayerHitStatisticsType.HitCount;
	}
}
