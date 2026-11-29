using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleRideFlyingCarUiGameplay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleRideFlyingCarUiGameplay? FbInstance;

	protected ToggleRideFlyingCarUiGameplay_SetValue? PocoInterface;

	public virtual IToggleRideFlyingCarUiGameplayConfig Config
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

	private ToggleRideFlyingCarUiGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleRideFlyingCarUiGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleRideFlyingCarUiGameplay_SetValue());
	}

	public static ToggleRideFlyingCarUiGameplay Create(Aki.TDConfigMgr.Action.Fb.ToggleRideFlyingCarUiGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleRideFlyingCarUiGameplay
		{
			FbInstance = instance
		};
	}

	public static ToggleRideFlyingCarUiGameplay CreateFromSetValue(ToggleRideFlyingCarUiGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleRideFlyingCarUiGameplay
		{
			PocoInterface = value
		};
	}

	public ToggleRideFlyingCarUiGameplay_SetValue ToSetValue()
	{
		return new ToggleRideFlyingCarUiGameplay_SetValue
		{
			Config = Config
		};
	}
}
