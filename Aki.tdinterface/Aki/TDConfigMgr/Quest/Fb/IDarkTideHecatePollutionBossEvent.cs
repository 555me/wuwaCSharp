using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideHecatePollutionBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideHecatePollutionBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideHecatePollutionBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideHecatePollutionBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideHecatePollutionBossEvent
		{
			Instance = instance.Value
		};
	}
}
