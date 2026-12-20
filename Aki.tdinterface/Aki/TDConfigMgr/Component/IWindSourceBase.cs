using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWindSourceBase
{
	protected Aki.TDConfigMgr.Component.Fb.IWindSourceBase? FbInstance;

	protected IWindSourceBase_SetValue? PocoInterface;

	public virtual EWindSourceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWindSourceType.Directional;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWindSourceBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IWindSourceBase_SetValue());
	}

	public static IWindSourceBase Create(Aki.TDConfigMgr.Component.Fb.IWindSourceBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWindSourceBase
		{
			FbInstance = instance
		};
	}

	public static IWindSourceBase CreateFromSetValue(IWindSourceBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWindSourceBase
		{
			PocoInterface = value
		};
	}

	public IWindSourceBase_SetValue ToSetValue()
	{
		return new IWindSourceBase_SetValue
		{
			Type = Type
		};
	}
}
