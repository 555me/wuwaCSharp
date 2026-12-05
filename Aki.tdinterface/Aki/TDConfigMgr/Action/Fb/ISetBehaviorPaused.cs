using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetBehaviorPaused
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetBehaviorPaused Instance;

	public virtual bool IsPaused => Instance.IsPaused;

	public static ISetBehaviorPaused Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetBehaviorPaused? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetBehaviorPaused
		{
			Instance = instance.Value
		};
	}
}
