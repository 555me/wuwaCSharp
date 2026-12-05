using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleMapMarkState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleMapMarkState? FbInstance;

	protected ToggleMapMarkState_SetValue? PocoInterface;

	public virtual EMapMarkState Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMapMarkState.Show;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ToggleMapMarkState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleMapMarkState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleMapMarkState_SetValue());
	}

	public static ToggleMapMarkState Create(Aki.TDConfigMgr.Action.Fb.ToggleMapMarkState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleMapMarkState
		{
			FbInstance = instance
		};
	}

	public static ToggleMapMarkState CreateFromSetValue(ToggleMapMarkState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleMapMarkState
		{
			PocoInterface = value
		};
	}

	public ToggleMapMarkState_SetValue ToSetValue()
	{
		return new ToggleMapMarkState_SetValue
		{
			Type = Type
		};
	}
}
