using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RollBlockGetReward : ActionParams
{
	private IRollBlockGetReward Instance;

	public static RollBlockGetReward Create(IRollBlockGetReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RollBlockGetReward
		{
			Instance = instance.Value
		};
	}
}
