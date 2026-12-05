using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleDragActorPlay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleDragActorPlay? FbInstance;

	protected ToggleDragActorPlay_SetValue? PocoInterface;

	public virtual IToggleDragActorPlayType Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ToggleDragActorPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleDragActorPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleDragActorPlay_SetValue());
	}

	public static ToggleDragActorPlay Create(Aki.TDConfigMgr.Action.Fb.ToggleDragActorPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleDragActorPlay
		{
			FbInstance = instance
		};
	}

	public static ToggleDragActorPlay CreateFromSetValue(ToggleDragActorPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleDragActorPlay
		{
			PocoInterface = value
		};
	}

	public ToggleDragActorPlay_SetValue ToSetValue()
	{
		return new ToggleDragActorPlay_SetValue
		{
			Config = Config
		};
	}
}
