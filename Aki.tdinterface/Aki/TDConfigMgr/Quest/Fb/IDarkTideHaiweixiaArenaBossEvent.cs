using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideHaiweixiaArenaBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideHaiweixiaArenaBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideHaiweixiaArenaBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideHaiweixiaArenaBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideHaiweixiaArenaBossEvent
		{
			Instance = instance.Value
		};
	}
}
