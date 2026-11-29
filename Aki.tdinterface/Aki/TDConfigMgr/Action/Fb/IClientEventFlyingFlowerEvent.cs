using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEventFlyingFlowerEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEventFlyingFlowerEvent Instance;

	public virtual EClientEventFlyingFlowerEventType Type => (EClientEventFlyingFlowerEventType)Instance.Type;

	public static IClientEventFlyingFlowerEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEventFlyingFlowerEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEventFlyingFlowerEvent
		{
			Instance = instance.Value
		};
	}
}
