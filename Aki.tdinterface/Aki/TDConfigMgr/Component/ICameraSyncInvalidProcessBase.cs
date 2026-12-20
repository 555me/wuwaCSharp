using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICameraSyncInvalidProcessBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICameraSyncInvalidProcessBase? FbInstance;

	protected ICameraSyncInvalidProcessBase_SetValue? PocoInterface;

	public virtual ECameraSyncInvalidProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraSyncInvalidProcess.Reset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICameraSyncInvalidProcessBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraSyncInvalidProcessBase_SetValue());
	}

	public static ICameraSyncInvalidProcessBase Create(Aki.TDConfigMgr.Component.Fb.ICameraSyncInvalidProcessBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraSyncInvalidProcessBase
		{
			FbInstance = instance
		};
	}

	public static ICameraSyncInvalidProcessBase CreateFromSetValue(ICameraSyncInvalidProcessBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraSyncInvalidProcessBase
		{
			PocoInterface = value
		};
	}

	public ICameraSyncInvalidProcessBase_SetValue ToSetValue()
	{
		return new ICameraSyncInvalidProcessBase_SetValue
		{
			Type = Type
		};
	}
}
