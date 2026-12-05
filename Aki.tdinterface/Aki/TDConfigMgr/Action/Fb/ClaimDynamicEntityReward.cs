using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClaimDynamicEntityReward : ActionParams
{
	private IClaimDynamicEntityReward Instance;

	private IClaimDynamicTrafficReward? _RewardTypeCache;

	private bool _RewardTypeInited;

	public virtual IClaimDynamicTrafficReward RewardType
	{
		get
		{
			if (_RewardTypeInited)
			{
				return _RewardTypeCache;
			}
			_RewardTypeInited = true;
			_RewardTypeCache = IClaimDynamicTrafficReward.Create(Instance.RewardType);
			return _RewardTypeCache;
		}
	}

	public static ClaimDynamicEntityReward Create(IClaimDynamicEntityReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClaimDynamicEntityReward
		{
			Instance = instance.Value
		};
	}
}
