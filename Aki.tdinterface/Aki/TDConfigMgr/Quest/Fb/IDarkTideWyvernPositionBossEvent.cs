using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideWyvernPositionBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideWyvernPositionBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideWyvernPositionBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideWyvernPositionBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideWyvernPositionBossEvent
		{
			Instance = instance.Value
		};
	}
}
