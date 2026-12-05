using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class LiveSetSc : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.LiveSetSc? FbInstance;

	protected LiveSetSc_SetValue? PocoInterface;

	public virtual ILiveScOperation Operation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operation;
			}
			return PocoInterface?.Operation;
		}
		set
		{
			GetOrCreatePoco().Operation = value;
		}
	}

	private LiveSetSc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LiveSetSc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LiveSetSc_SetValue());
	}

	public static LiveSetSc Create(Aki.TDConfigMgr.Action.Fb.LiveSetSc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LiveSetSc
		{
			FbInstance = instance
		};
	}

	public static LiveSetSc CreateFromSetValue(LiveSetSc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LiveSetSc
		{
			PocoInterface = value
		};
	}

	public LiveSetSc_SetValue ToSetValue()
	{
		return new LiveSetSc_SetValue
		{
			Operation = Operation
		};
	}
}
