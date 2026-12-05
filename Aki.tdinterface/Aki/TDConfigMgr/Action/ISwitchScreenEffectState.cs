using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchScreenEffectState : ISwitchEffectStateEffectBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchScreenEffectState? FbInstance;

	protected new ISwitchScreenEffectState_SetValue? PocoInterface;

	public override ESwitchEffectStateEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESwitchEffectStateEffectType.ScreenEffect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	private ISwitchScreenEffectState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchScreenEffectState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchScreenEffectState_SetValue());
	}

	public static ISwitchScreenEffectState Create(Aki.TDConfigMgr.Action.Fb.ISwitchScreenEffectState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchScreenEffectState
		{
			FbInstance = instance
		};
	}

	public static ISwitchScreenEffectState CreateFromSetValue(ISwitchScreenEffectState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchScreenEffectState
		{
			PocoInterface = value
		};
	}

	public new ISwitchScreenEffectState_SetValue ToSetValue()
	{
		return new ISwitchScreenEffectState_SetValue
		{
			Type = Type,
			Path = Path
		};
	}
}
