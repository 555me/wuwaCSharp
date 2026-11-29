using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPavedWayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPavedWayConfig Instance;

	public virtual bool AutoSprint => Instance.AutoSprint;

	public static IPavedWayConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPavedWayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPavedWayConfig
		{
			Instance = instance.Value
		};
	}
}
