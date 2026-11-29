using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpecialCustomLoadingOption
{
	protected Aki.TDConfigMgr.Action.Fb.ISpecialCustomLoadingOption? FbInstance;

	protected ISpecialCustomLoadingOption_SetValue? PocoInterface;

	public virtual ESpecialCustomLoadingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpecialCustomLoadingType.HonamiStory;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpecialCustomLoadingOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecialCustomLoadingOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecialCustomLoadingOption_SetValue());
	}

	public static ISpecialCustomLoadingOption Create(Aki.TDConfigMgr.Action.Fb.ISpecialCustomLoadingOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecialCustomLoadingOption
		{
			FbInstance = instance
		};
	}

	public static ISpecialCustomLoadingOption CreateFromSetValue(ISpecialCustomLoadingOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecialCustomLoadingOption
		{
			PocoInterface = value
		};
	}

	public ISpecialCustomLoadingOption_SetValue ToSetValue()
	{
		return new ISpecialCustomLoadingOption_SetValue
		{
			Type = Type
		};
	}
}
