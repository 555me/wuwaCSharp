using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicEntityRewardComponent : IComponentBase
{
	private IDynamicEntityRewardComponent Instance;

	private IDynamicTrafficReward? _RewardTypeCache;

	private bool _RewardTypeInited;

	private List<EClaimDynamicEntityRewardType>? _ClaimTypesCache;

	private bool _ClaimTypesInited;

	private List<ActionInfo>? _RewardActionsCache;

	private bool _RewardActionsInited;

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

	public virtual IDynamicTrafficReward RewardType
	{
		get
		{
			if (_RewardTypeInited)
			{
				return _RewardTypeCache;
			}
			_RewardTypeInited = true;
			_RewardTypeCache = IDynamicTrafficReward.Create(Instance.RewardType);
			return _RewardTypeCache;
		}
	}

	public virtual List<EClaimDynamicEntityRewardType>? ClaimTypes
	{
		get
		{
			if (_ClaimTypesInited)
			{
				return _ClaimTypesCache;
			}
			_ClaimTypesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int claimTypesLength = Instance.ClaimTypesLength;
			_ClaimTypesCache = new List<EClaimDynamicEntityRewardType>(claimTypesLength);
			for (int i = 0; i < claimTypesLength; i++)
			{
				_ClaimTypesCache.Add((EClaimDynamicEntityRewardType)Instance.ClaimTypes(i));
			}
			return _ClaimTypesCache;
		}
	}

	public virtual List<ActionInfo>? RewardActions
	{
		get
		{
			if (_RewardActionsInited)
			{
				return _RewardActionsCache;
			}
			_RewardActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int rewardActionsLength = Instance.RewardActionsLength;
			_RewardActionsCache = new List<ActionInfo>(rewardActionsLength);
			for (int i = 0; i < rewardActionsLength; i++)
			{
				_RewardActionsCache.Add(ActionInfo.Create(Instance.RewardActions(i)));
			}
			return _RewardActionsCache;
		}
	}

	public static DynamicEntityRewardComponent Create(IDynamicEntityRewardComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicEntityRewardComponent
		{
			Instance = instance.Value
		};
	}
}
