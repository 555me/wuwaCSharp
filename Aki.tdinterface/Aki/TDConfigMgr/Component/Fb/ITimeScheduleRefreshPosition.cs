using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScheduleRefreshPosition
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleRefreshPosition Instance;

	public virtual ETimeScheduleRefreshPositionType Type => (ETimeScheduleRefreshPositionType)Instance.Type;

	public static ITimeScheduleRefreshPosition Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScheduleRefreshPosition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScheduleRefreshPosition
		{
			Instance = instance.Value
		};
	}
}
