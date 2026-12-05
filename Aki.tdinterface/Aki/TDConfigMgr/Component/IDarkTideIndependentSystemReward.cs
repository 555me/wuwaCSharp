using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideIndependentSystemReward : IIndependentSystemRewardType
{
	protected new Aki.TDConfigMgr.Component.Fb.IDarkTideIndependentSystemReward? FbInstance;

	protected new IDarkTideIndependentSystemReward_SetValue? PocoInterface;

	public override EIndependentSystemRewardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EIndependentSystemRewardType.DarkTide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int RewardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RewardId;
		}
		set
		{
			GetOrCreatePoco().RewardId = value;
		}
	}

	public virtual List<int>? RewardIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardIdList;
			}
			return PocoInterface?.RewardIdList;
		}
		set
		{
			GetOrCreatePoco().RewardIdList = value;
		}
	}

	private IDarkTideIndependentSystemReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideIndependentSystemReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideIndependentSystemReward_SetValue());
	}

	public static IDarkTideIndependentSystemReward Create(Aki.TDConfigMgr.Component.Fb.IDarkTideIndependentSystemReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideIndependentSystemReward
		{
			FbInstance = instance
		};
	}

	public static IDarkTideIndependentSystemReward CreateFromSetValue(IDarkTideIndependentSystemReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideIndependentSystemReward
		{
			PocoInterface = value
		};
	}

	public new IDarkTideIndependentSystemReward_SetValue ToSetValue()
	{
		return new IDarkTideIndependentSystemReward_SetValue
		{
			Type = Type,
			RewardId = RewardId,
			RewardIdList = RewardIdList
		};
	}
}
