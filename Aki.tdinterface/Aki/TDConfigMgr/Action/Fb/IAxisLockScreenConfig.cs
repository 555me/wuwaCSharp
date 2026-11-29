using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAxisLockScreenConfig : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAxisLockScreenConfig Instance;

	public virtual float TriggerAngle => Instance.TriggerAngle;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float FadeOutTime => Instance.FadeOutTime;

	public static IAxisLockScreenConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IAxisLockScreenConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAxisLockScreenConfig
		{
			Instance = instance.Value
		};
	}
}
