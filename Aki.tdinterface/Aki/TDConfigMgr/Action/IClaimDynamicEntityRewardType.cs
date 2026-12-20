using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClaimDynamicEntityRewardType
{
	protected Aki.TDConfigMgr.Action.Fb.IClaimDynamicEntityRewardType? FbInstance;

	protected IClaimDynamicEntityRewardType_SetValue? PocoInterface;

	public virtual EDynamicEntityRewardType Type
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

	private IClaimDynamicEntityRewardType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IClaimDynamicEntityRewardType_SetValue());
	}

	public static IClaimDynamicEntityRewardType Create(Aki.TDConfigMgr.Action.Fb.IClaimDynamicEntityRewardType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClaimDynamicEntityRewardType
		{
			FbInstance = instance
		};
	}

	public static IClaimDynamicEntityRewardType CreateFromSetValue(IClaimDynamicEntityRewardType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClaimDynamicEntityRewardType
		{
			PocoInterface = value
		};
	}

	public IClaimDynamicEntityRewardType_SetValue ToSetValue()
	{
		return new IClaimDynamicEntityRewardType_SetValue
		{
			Type = Type
		};
	}
}
