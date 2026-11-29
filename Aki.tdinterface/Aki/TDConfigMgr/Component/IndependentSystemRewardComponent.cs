using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IndependentSystemRewardComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IndependentSystemRewardComponent? FbInstance;

	protected new IndependentSystemRewardComponent_SetValue? PocoInterface;

	private IDarkTideIndependentSystemReward _RewardTypeCache;

	private bool _RewardTypeInited;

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

	public virtual IDarkTideIndependentSystemReward RewardType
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
				_RewardTypeCache = IDarkTideIndependentSystemReward.Create(FbInstance.RewardType);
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

	private IndependentSystemRewardComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IndependentSystemRewardComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IndependentSystemRewardComponent_SetValue());
	}

	public static IndependentSystemRewardComponent Create(Aki.TDConfigMgr.Component.Fb.IndependentSystemRewardComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IndependentSystemRewardComponent
		{
			FbInstance = instance
		};
	}

	public static IndependentSystemRewardComponent CreateFromSetValue(IndependentSystemRewardComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IndependentSystemRewardComponent
		{
			PocoInterface = value
		};
	}

	public new IndependentSystemRewardComponent_SetValue ToSetValue()
	{
		return new IndependentSystemRewardComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			RewardType = RewardType
		};
	}
}
