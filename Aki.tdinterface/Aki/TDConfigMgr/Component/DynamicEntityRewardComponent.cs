using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicEntityRewardComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicEntityRewardComponent? FbInstance;

	protected new DynamicEntityRewardComponent_SetValue? PocoInterface;

	private IDynamicTrafficReward _RewardTypeCache;

	private bool _RewardTypeInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _RewardActionsCache;

	private bool _RewardActionsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IDynamicTrafficReward RewardType
	{
		get
		{
			if (_RewardTypeInited)
			{
				return _RewardTypeCache;
			}
			_RewardTypeInited = true;
			if (FbInstance != null)
			{
				_RewardTypeCache = IDynamicTrafficReward.Create(FbInstance.RewardType);
			}
			else
			{
				_RewardTypeCache = PocoInterface?.RewardType;
			}
			return _RewardTypeCache;
		}
		set
		{
			GetOrCreatePoco().RewardType = value;
			_RewardTypeInited = false;
		}
	}

	public virtual List<EClaimDynamicEntityRewardType>? ClaimTypes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ClaimTypes;
			}
			return PocoInterface?.ClaimTypes;
		}
		set
		{
			GetOrCreatePoco().ClaimTypes = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? RewardActions
	{
		get
		{
			if (_RewardActionsInited)
			{
				return _RewardActionsCache;
			}
			_RewardActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> rewardActions = FbInstance.RewardActions;
				if (rewardActions != null)
				{
					_RewardActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(rewardActions.Count);
					for (int i = 0; i < rewardActions.Count; i++)
					{
						_RewardActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(rewardActions[i]));
					}
				}
			}
			else
			{
				_RewardActionsCache = PocoInterface?.RewardActions;
			}
			return _RewardActionsCache;
		}
		set
		{
			GetOrCreatePoco().RewardActions = value;
			_RewardActionsInited = false;
		}
	}

	private DynamicEntityRewardComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicEntityRewardComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicEntityRewardComponent_SetValue());
	}

	public static DynamicEntityRewardComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicEntityRewardComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicEntityRewardComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicEntityRewardComponent CreateFromSetValue(DynamicEntityRewardComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicEntityRewardComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicEntityRewardComponent_SetValue ToSetValue()
	{
		return new DynamicEntityRewardComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RewardType = RewardType,
			ClaimTypes = ClaimTypes,
			RewardActions = RewardActions
		};
	}
}
