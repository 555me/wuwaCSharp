using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetSportsState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetSportsState? FbInstance;

	protected SetSportsState_SetValue? PocoInterface;

	public virtual ISportConfig Config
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

	private SetSportsState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetSportsState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetSportsState_SetValue());
	}

	public static SetSportsState Create(Aki.TDConfigMgr.Action.Fb.SetSportsState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetSportsState
		{
			FbInstance = instance
		};
	}

	public static SetSportsState CreateFromSetValue(SetSportsState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetSportsState
		{
			PocoInterface = value
		};
	}

	public SetSportsState_SetValue ToSetValue()
	{
		return new SetSportsState_SetValue
		{
			Config = Config
		};
	}
}
