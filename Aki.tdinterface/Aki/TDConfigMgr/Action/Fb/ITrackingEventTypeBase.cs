using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrackingEventTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrackingEventTypeBase Instance;

	public virtual ETrackingEventType Type => (ETrackingEventType)Instance.Type;

	public static ITrackingEventTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrackingEventTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackingEventTypeBase
		{
			Instance = instance.Value
		};
	}
}
