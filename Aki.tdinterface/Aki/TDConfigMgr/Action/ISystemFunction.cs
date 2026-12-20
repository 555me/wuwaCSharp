using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISystemFunction
{
	protected Aki.TDConfigMgr.Action.Fb.ISystemFunction? FbInstance;

	protected ISystemFunction_SetValue? PocoInterface;

	public virtual ESystemFunction Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemFunction.BuyGoods;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISystemFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISystemFunction_SetValue());
	}

	public static ISystemFunction Create(Aki.TDConfigMgr.Action.Fb.ISystemFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISystemFunction
		{
			FbInstance = instance
		};
	}

	public static ISystemFunction CreateFromSetValue(ISystemFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISystemFunction
		{
			PocoInterface = value
		};
	}

	public ISystemFunction_SetValue ToSetValue()
	{
		return new ISystemFunction_SetValue
		{
			Type = Type
		};
	}
}
