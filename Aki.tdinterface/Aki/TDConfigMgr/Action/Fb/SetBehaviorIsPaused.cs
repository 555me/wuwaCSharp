using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetBehaviorIsPaused : ActionParams
{
	private ISetBehaviorIsPaused Instance;

	public virtual bool IsPaused => Instance.IsPaused;

	public static SetBehaviorIsPaused Create(ISetBehaviorIsPaused? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetBehaviorIsPaused
		{
			Instance = instance.Value
		};
	}
}
