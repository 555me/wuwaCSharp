using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IndependentSystemRewardComponent : IComponentBase
{
	private IIndependentSystemRewardComponent Instance;

	private IDarkTideIndependentSystemReward? _RewardTypeCache;

	private bool _RewardTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IDarkTideIndependentSystemReward RewardType
	{
		get
		{
			if (_RewardTypeInited)
			{
				return _RewardTypeCache;
			}
			_RewardTypeInited = true;
			_RewardTypeCache = IDarkTideIndependentSystemReward.Create(Instance.RewardType);
			return _RewardTypeCache;
		}
	}

	public static IndependentSystemRewardComponent Create(IIndependentSystemRewardComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IndependentSystemRewardComponent
		{
			Instance = instance.Value
		};
	}
}
