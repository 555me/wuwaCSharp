using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchEffectStateEffectBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISwitchEffectStateEffectBase? FbInstance;

	protected ISwitchEffectStateEffectBase_SetValue? PocoInterface;

	public virtual ESwitchEffectStateEffectType Type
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

	private ISwitchEffectStateEffectBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchEffectStateEffectBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchEffectStateEffectBase_SetValue());
	}

	public static ISwitchEffectStateEffectBase Create(Aki.TDConfigMgr.Action.Fb.ISwitchEffectStateEffectBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchEffectStateEffectBase
		{
			FbInstance = instance
		};
	}

	public static ISwitchEffectStateEffectBase CreateFromSetValue(ISwitchEffectStateEffectBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchEffectStateEffectBase
		{
			PocoInterface = value
		};
	}

	public ISwitchEffectStateEffectBase_SetValue ToSetValue()
	{
		return new ISwitchEffectStateEffectBase_SetValue
		{
			Type = Type
		};
	}
}
