using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideReceiveChestReward : ActionParams
{
	private IDarkTideReceiveChestReward Instance;

	public static DarkTideReceiveChestReward Create(IDarkTideReceiveChestReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideReceiveChestReward
		{
			Instance = instance.Value
		};
	}
}
