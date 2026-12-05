using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwitchEffectState : PlayEffect2
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwitchEffectState? FbInstance;

	protected new ISwitchEffectState_SetValue? PocoInterface;

	public override EEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string Path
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

	public virtual ISwitchEffectStateEffectBase EffectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectType;
			}
			return PocoInterface?.EffectType;
		}
		set
		{
			GetOrCreatePoco().EffectType = value;
		}
	}

	public virtual int TargetStateIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetStateIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetStateIndex;
		}
		set
		{
			GetOrCreatePoco().TargetStateIndex = value;
		}
	}

	private ISwitchEffectState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwitchEffectState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwitchEffectState_SetValue());
	}

	public static ISwitchEffectState Create(Aki.TDConfigMgr.Action.Fb.ISwitchEffectState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwitchEffectState
		{
			FbInstance = instance
		};
	}

	public static ISwitchEffectState CreateFromSetValue(ISwitchEffectState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwitchEffectState
		{
			PocoInterface = value
		};
	}

	public new ISwitchEffectState_SetValue ToSetValue()
	{
		return new ISwitchEffectState_SetValue
		{
			Type = Type,
			Path = Path,
			EffectType = EffectType,
			TargetStateIndex = TargetStateIndex
		};
	}
}
