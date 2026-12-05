using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClaimDungeonReward : ActionParams
{
	private IClaimDungeonReward Instance;

	public static ClaimDungeonReward Create(IClaimDungeonReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClaimDungeonReward
		{
			Instance = instance.Value
		};
	}
}
