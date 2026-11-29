using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DangoAbyssReceiveReward : ActionParams
{
	private IDangoAbyssReceiveReward Instance;

	public static DangoAbyssReceiveReward Create(IDangoAbyssReceiveReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DangoAbyssReceiveReward
		{
			Instance = instance.Value
		};
	}
}
