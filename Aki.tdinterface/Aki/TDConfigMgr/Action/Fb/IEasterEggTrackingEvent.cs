using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEasterEggTrackingEvent : ITrackingEventTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEasterEggTrackingEvent Instance;

	public override ETrackingEventType Type => (ETrackingEventType)Instance.Type;

	public virtual int EasterEggId => Instance.EasterEggId;

	public static IEasterEggTrackingEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IEasterEggTrackingEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEasterEggTrackingEvent
		{
			Instance = instance.Value
		};
	}
}
