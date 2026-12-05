using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestPlayerBeDamage : IQuestPlayerHitStatisticsType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerBeDamage Instance;

	public override EPlayerHitStatisticsType Type => (EPlayerHitStatisticsType)Instance.Type;

	public virtual EPlayerDamageInfoType StatisticsType => (EPlayerDamageInfoType)Instance.StatisticsType;

	public static IQuestPlayerBeDamage Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerBeDamage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestPlayerBeDamage
		{
			Instance = instance.Value
		};
	}
}
