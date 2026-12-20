using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IIndependentSystemRewardType
{
	protected Aki.TDConfigMgr.Component.Fb.IIndependentSystemRewardType? FbInstance;

	protected IIndependentSystemRewardType_SetValue? PocoInterface;

	public virtual EIndependentSystemRewardType Type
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

	private IIndependentSystemRewardType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IIndependentSystemRewardType_SetValue());
	}

	public static IIndependentSystemRewardType Create(Aki.TDConfigMgr.Component.Fb.IIndependentSystemRewardType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IIndependentSystemRewardType
		{
			FbInstance = instance
		};
	}

	public static IIndependentSystemRewardType CreateFromSetValue(IIndependentSystemRewardType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IIndependentSystemRewardType
		{
			PocoInterface = value
		};
	}

	public IIndependentSystemRewardType_SetValue ToSetValue()
	{
		return new IIndependentSystemRewardType_SetValue
		{
			Type = Type
		};
	}
}
