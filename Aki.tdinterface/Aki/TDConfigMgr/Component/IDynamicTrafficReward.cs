using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicTrafficReward : IDynamicEntityRewardType
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicTrafficReward? FbInstance;

	protected new IDynamicTrafficReward_SetValue? PocoInterface;

	public override EDynamicEntityRewardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicEntityRewardType.Traffic;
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

	private IDynamicTrafficReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicTrafficReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicTrafficReward_SetValue());
	}

	public static IDynamicTrafficReward Create(Aki.TDConfigMgr.Component.Fb.IDynamicTrafficReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicTrafficReward
		{
			FbInstance = instance
		};
	}

	public static IDynamicTrafficReward CreateFromSetValue(IDynamicTrafficReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicTrafficReward
		{
			PocoInterface = value
		};
	}

	public new IDynamicTrafficReward_SetValue ToSetValue()
	{
		return new IDynamicTrafficReward_SetValue
		{
			Type = Type,
			RewardId = RewardId
		};
	}
}
