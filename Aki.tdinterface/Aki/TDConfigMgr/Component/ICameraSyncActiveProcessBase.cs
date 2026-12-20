using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICameraSyncActiveProcessBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICameraSyncActiveProcessBase? FbInstance;

	protected ICameraSyncActiveProcessBase_SetValue? PocoInterface;

	public virtual ECameraSyncActiveProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraSyncActiveProcess.AlignThenSync;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICameraSyncActiveProcessBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraSyncActiveProcessBase_SetValue());
	}

	public static ICameraSyncActiveProcessBase Create(Aki.TDConfigMgr.Component.Fb.ICameraSyncActiveProcessBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraSyncActiveProcessBase
		{
			FbInstance = instance
		};
	}

	public static ICameraSyncActiveProcessBase CreateFromSetValue(ICameraSyncActiveProcessBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraSyncActiveProcessBase
		{
			PocoInterface = value
		};
	}

	public ICameraSyncActiveProcessBase_SetValue ToSetValue()
	{
		return new ICameraSyncActiveProcessBase_SetValue
		{
			Type = Type
		};
	}
}
