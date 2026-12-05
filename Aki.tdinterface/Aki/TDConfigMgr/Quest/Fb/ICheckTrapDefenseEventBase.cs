using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckTrapDefenseEventBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseEventBase Instance;

	public virtual ECheckTrapDefenseEvent Type => (ECheckTrapDefenseEvent)Instance.Type;

	public static ICheckTrapDefenseEventBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseEventBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckTrapDefenseEventBase
		{
			Instance = instance.Value
		};
	}
}
