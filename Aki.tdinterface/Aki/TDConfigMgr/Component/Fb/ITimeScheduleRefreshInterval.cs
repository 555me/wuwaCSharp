using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleRefreshInterval
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleRefreshInterval Instance;

	public virtual float MaxInterval => Instance.MaxInterval;

	public virtual float MinInterval => Instance.MinInterval;

	public static ITimeScheduleRefreshInterval Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleRefreshInterval? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleRefreshInterval
		{
			Instance = instance.Value
		};
	}
}
