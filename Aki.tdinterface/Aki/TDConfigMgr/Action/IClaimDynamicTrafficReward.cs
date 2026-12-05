using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClaimDynamicTrafficReward : IClaimDynamicEntityRewardType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClaimDynamicTrafficReward? FbInstance;

	protected new IClaimDynamicTrafficReward_SetValue? PocoInterface;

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

	private IClaimDynamicTrafficReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClaimDynamicTrafficReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClaimDynamicTrafficReward_SetValue());
	}

	public static IClaimDynamicTrafficReward Create(Aki.TDConfigMgr.Action.Fb.IClaimDynamicTrafficReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClaimDynamicTrafficReward
		{
			FbInstance = instance
		};
	}

	public static IClaimDynamicTrafficReward CreateFromSetValue(IClaimDynamicTrafficReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClaimDynamicTrafficReward
		{
			PocoInterface = value
		};
	}

	public new IClaimDynamicTrafficReward_SetValue ToSetValue()
	{
		return new IClaimDynamicTrafficReward_SetValue
		{
			Type = Type
		};
	}
}
