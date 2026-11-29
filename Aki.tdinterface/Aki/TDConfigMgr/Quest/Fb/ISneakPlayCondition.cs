using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISneakPlayCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISneakPlayCondition Instance;

	public virtual int Time => Instance.Time;

	public static ISneakPlayCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISneakPlayCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISneakPlayCondition
		{
			Instance = instance.Value
		};
	}
}
