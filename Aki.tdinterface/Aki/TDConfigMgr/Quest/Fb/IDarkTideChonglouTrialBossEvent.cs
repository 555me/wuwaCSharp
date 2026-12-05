using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideChonglouTrialBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideChonglouTrialBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideChonglouTrialBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideChonglouTrialBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideChonglouTrialBossEvent
		{
			Instance = instance.Value
		};
	}
}
