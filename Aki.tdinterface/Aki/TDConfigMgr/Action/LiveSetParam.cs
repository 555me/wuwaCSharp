using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LiveSetParam : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LiveSetParam? FbInstance;

	protected LiveSetParam_SetValue? PocoInterface;

	public virtual ILiveParamConfig Param
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Param;
			}
			return PocoInterface?.Param;
		}
		set
		{
			GetOrCreatePoco().Param = value;
		}
	}

	private LiveSetParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LiveSetParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LiveSetParam_SetValue());
	}

	public static LiveSetParam Create(Aki.TDConfigMgr.Action.Fb.LiveSetParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LiveSetParam
		{
			FbInstance = instance
		};
	}

	public static LiveSetParam CreateFromSetValue(LiveSetParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LiveSetParam
		{
			PocoInterface = value
		};
	}

	public LiveSetParam_SetValue ToSetValue()
	{
		return new LiveSetParam_SetValue
		{
			Param = Param
		};
	}
}
