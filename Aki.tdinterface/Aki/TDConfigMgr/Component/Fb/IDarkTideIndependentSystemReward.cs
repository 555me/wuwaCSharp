using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideIndependentSystemReward : IIndependentSystemRewardType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideIndependentSystemReward Instance;

	private List<int>? _RewardIdListCache;

	private bool _RewardIdListInited;

	public override EIndependentSystemRewardType Type => (EIndependentSystemRewardType)Instance.Type;

	public virtual int RewardId => Instance.RewardId;

	public virtual List<int>? RewardIdList
	{
		get
		{
			if (_RewardIdListInited)
			{
				return _RewardIdListCache;
			}
			_RewardIdListInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int rewardIdListLength = Instance.RewardIdListLength;
			_RewardIdListCache = new List<int>(rewardIdListLength);
			for (int i = 0; i < rewardIdListLength; i++)
			{
				_RewardIdListCache.Add(Instance.RewardIdList(i));
			}
			return _RewardIdListCache;
		}
	}

	public static IDarkTideIndependentSystemReward Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideIndependentSystemReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideIndependentSystemReward
		{
			Instance = instance.Value
		};
	}
}
