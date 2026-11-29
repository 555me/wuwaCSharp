using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleNpcSource
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleNpcSource Instance;

	public virtual ETimeScheduleNpcSourceType Type => (ETimeScheduleNpcSourceType)Instance.Type;

	public static ITimeScheduleNpcSource Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleNpcSource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleNpcSource
		{
			Instance = instance.Value
		};
	}
}
