using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPetalGrabEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPetalGrabEvent Instance;

	public virtual EPetalGrabEventType EventType => (EPetalGrabEventType)Instance.EventType;

	public virtual string State => Instance.State;

	public static IPetalGrabEvent Create(Aki.UniverseEditor.Interface.Fbs.Component.IPetalGrabEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalGrabEvent
		{
			Instance = instance.Value
		};
	}
}
