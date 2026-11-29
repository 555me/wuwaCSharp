using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideXinjilemuChaseBossEvent : IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideXinjilemuChaseBossEvent Instance;

	public override EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideXinjilemuChaseBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideXinjilemuChaseBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideXinjilemuChaseBossEvent
		{
			Instance = instance.Value
		};
	}
}
