namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestPlayerBeDamageT
{
	public EPlayerHitStatisticsType Type { get; set; }

	public EPlayerDamageInfoType StatisticsType { get; set; }

	public IQuestPlayerBeDamageT()
	{
		Type = EPlayerHitStatisticsType.HitCount;
		StatisticsType = EPlayerDamageInfoType.DamagePoint;
	}
}
