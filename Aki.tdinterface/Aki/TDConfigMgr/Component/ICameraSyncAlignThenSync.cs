using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICameraSyncAlignThenSync : ICameraSyncActiveProcessBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICameraSyncAlignThenSync? FbInstance;

	protected new ICameraSyncAlignThenSync_SetValue? PocoInterface;

	public override ECameraSyncActiveProcess Type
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

	private ICameraSyncAlignThenSync_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICameraSyncAlignThenSync_SetValue());
	}

	public static ICameraSyncAlignThenSync Create(Aki.TDConfigMgr.Component.Fb.ICameraSyncAlignThenSync? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraSyncAlignThenSync
		{
			FbInstance = instance
		};
	}

	public static ICameraSyncAlignThenSync CreateFromSetValue(ICameraSyncAlignThenSync_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraSyncAlignThenSync
		{
			PocoInterface = value
		};
	}

	public new ICameraSyncAlignThenSync_SetValue ToSetValue()
	{
		return new ICameraSyncAlignThenSync_SetValue
		{
			Type = Type
		};
	}
}
