using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICameraSyncInvalidReset : ICameraSyncInvalidProcessBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICameraSyncInvalidReset? FbInstance;

	protected new ICameraSyncInvalidReset_SetValue? PocoInterface;

	public override ECameraSyncInvalidProcess Type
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

	private ICameraSyncInvalidReset_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraSyncInvalidReset_SetValue());
	}

	public static ICameraSyncInvalidReset Create(Aki.TDConfigMgr.Component.Fb.ICameraSyncInvalidReset? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraSyncInvalidReset
		{
			FbInstance = instance
		};
	}

	public static ICameraSyncInvalidReset CreateFromSetValue(ICameraSyncInvalidReset_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraSyncInvalidReset
		{
			PocoInterface = value
		};
	}

	public new ICameraSyncInvalidReset_SetValue ToSetValue()
	{
		return new ICameraSyncInvalidReset_SetValue
		{
			Type = Type
		};
	}
}
