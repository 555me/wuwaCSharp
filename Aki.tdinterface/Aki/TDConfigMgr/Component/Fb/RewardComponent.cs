using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RewardComponent : IComponentBase
{
	private IRewardComponent Instance;

	private IRewardRefreshConfig? _RefreshConfigCache;

	private bool _RefreshConfigInited;

	private List<int>? _RewardIdListCache;

	private bool _RewardIdListInited;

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

	public virtual int RewardId => Instance.RewardId;

	public virtual ERewardType RewardType => (ERewardType)Instance.RewardType;

	public virtual EDropEvent? DropOnEvent
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EDropEvent)Instance.DropOnEvent;
		}
	}

	public virtual IRewardRefreshConfig? RefreshConfig
	{
		get
		{
			if (_RefreshConfigInited)
			{
				return _RefreshConfigCache;
			}
			_RefreshConfigInited = true;
			_RefreshConfigCache = IRewardRefreshConfig.Create(Instance.RefreshConfig);
			return _RefreshConfigCache;
		}
	}

	public virtual List<int>? RewardIdList
	{
		get
		{
			if (_RewardIdListInited)
			{
				return _RewardIdListCache;
			}
			_RewardIdListInited = true;
			if ((Instance.NullMask & 4) == 0)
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

	public static RewardComponent Create(IRewardComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RewardComponent
		{
			Instance = instance.Value
		};
	}
}
