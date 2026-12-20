using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableAoiNotify : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableAoiNotify? FbInstance;

	protected EnableAoiNotify_SetValue? PocoInterface;

	public virtual EAoiNotifyState State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return EAoiNotifyState.Open;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private EnableAoiNotify_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new EnableAoiNotify_SetValue());
	}

	public static EnableAoiNotify Create(Aki.TDConfigMgr.Action.Fb.EnableAoiNotify? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableAoiNotify
		{
			FbInstance = instance
		};
	}

	public static EnableAoiNotify CreateFromSetValue(EnableAoiNotify_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableAoiNotify
		{
			PocoInterface = value
		};
	}

	public EnableAoiNotify_SetValue ToSetValue()
	{
		return new EnableAoiNotify_SetValue
		{
			State = State
		};
	}
}
