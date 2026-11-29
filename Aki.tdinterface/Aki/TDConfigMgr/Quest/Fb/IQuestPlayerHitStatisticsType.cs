using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestPlayerHitStatisticsType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerHitStatisticsType Instance;

	public virtual EPlayerHitStatisticsType Type => (EPlayerHitStatisticsType)Instance.Type;

	public static IQuestPlayerHitStatisticsType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerHitStatisticsType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestPlayerHitStatisticsType
		{
			Instance = instance.Value
		};
	}
}
