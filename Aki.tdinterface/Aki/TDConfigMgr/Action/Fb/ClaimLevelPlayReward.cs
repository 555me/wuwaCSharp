using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClaimLevelPlayReward : ActionParams
{
	private IClaimLevelPlayReward Instance;

	public static ClaimLevelPlayReward Create(IClaimLevelPlayReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClaimLevelPlayReward
		{
			Instance = instance.Value
		};
	}
}
