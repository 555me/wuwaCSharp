using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DangoAbyssActivatePortal : ActionParams
{
	private IDangoAbyssActivatePortal Instance;

	public static DangoAbyssActivatePortal Create(IDangoAbyssActivatePortal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DangoAbyssActivatePortal
		{
			Instance = instance.Value
		};
	}
}
