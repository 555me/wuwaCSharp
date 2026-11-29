using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClaimDynamicEntityReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClaimDynamicEntityReward? FbInstance;

	protected ClaimDynamicEntityReward_SetValue? PocoInterface;

	private IClaimDynamicTrafficReward _RewardTypeCache;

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
			if (FbInstance != null)
			{
				_RewardTypeCache = IClaimDynamicTrafficReward.Create(FbInstance.RewardType);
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

	private ClaimDynamicEntityReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ClaimDynamicEntityReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ClaimDynamicEntityReward_SetValue());
	}

	public static ClaimDynamicEntityReward Create(Aki.TDConfigMgr.Action.Fb.ClaimDynamicEntityReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClaimDynamicEntityReward
		{
			FbInstance = instance
		};
	}

	public static ClaimDynamicEntityReward CreateFromSetValue(ClaimDynamicEntityReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ClaimDynamicEntityReward
		{
			PocoInterface = value
		};
	}

	public ClaimDynamicEntityReward_SetValue ToSetValue()
	{
		return new ClaimDynamicEntityReward_SetValue
		{
			RewardType = RewardType
		};
	}
}
