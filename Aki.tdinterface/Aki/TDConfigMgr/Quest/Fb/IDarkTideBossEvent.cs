using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDarkTideBossEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideBossEvent Instance;

	public virtual EDarkTideBossEventType Type => (EDarkTideBossEventType)Instance.Type;

	public static IDarkTideBossEvent Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDarkTideBossEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideBossEvent
		{
			Instance = instance.Value
		};
	}
}
