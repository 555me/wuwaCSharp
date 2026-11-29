using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class OpenSimpleGameplay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.OpenSimpleGameplay? FbInstance;

	protected OpenSimpleGameplay_SetValue? PocoInterface;

	public virtual IUiGame GameplayConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GameplayConfig;
			}
			return PocoInterface?.GameplayConfig;
		}
		set
		{
			GetOrCreatePoco().GameplayConfig = value;
		}
	}

	public virtual string? FinishSendSelfEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FinishSendSelfEvent;
			}
			return PocoInterface?.FinishSendSelfEvent;
		}
		set
		{
			GetOrCreatePoco().FinishSendSelfEvent = value;
		}
	}

	public virtual string? FailSendSelfEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FailSendSelfEvent;
			}
			return PocoInterface?.FailSendSelfEvent;
		}
		set
		{
			GetOrCreatePoco().FailSendSelfEvent = value;
		}
	}

	private OpenSimpleGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("OpenSimpleGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new OpenSimpleGameplay_SetValue());
	}

	public static OpenSimpleGameplay Create(Aki.TDConfigMgr.Action.Fb.OpenSimpleGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new OpenSimpleGameplay
		{
			FbInstance = instance
		};
	}

	public static OpenSimpleGameplay CreateFromSetValue(OpenSimpleGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new OpenSimpleGameplay
		{
			PocoInterface = value
		};
	}

	public OpenSimpleGameplay_SetValue ToSetValue()
	{
		return new OpenSimpleGameplay_SetValue
		{
			GameplayConfig = GameplayConfig,
			FinishSendSelfEvent = FinishSendSelfEvent,
			FailSendSelfEvent = FailSendSelfEvent
		};
	}
}
