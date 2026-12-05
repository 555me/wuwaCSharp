using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkEffectStop : ITalkEffectActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkEffectStop? FbInstance;

	protected new ITalkEffectStop_SetValue? PocoInterface;

	public override ETalkEffectActionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkEffectActionType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<string>? EffectKeys
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectKeys;
			}
			return PocoInterface?.EffectKeys;
		}
		set
		{
			GetOrCreatePoco().EffectKeys = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual bool? ImmediatelyDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ImmediatelyDestroy;
			}
			return PocoInterface?.ImmediatelyDestroy;
		}
		set
		{
			GetOrCreatePoco().ImmediatelyDestroy = value;
		}
	}

	private ITalkEffectStop_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkEffectStop 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkEffectStop_SetValue());
	}

	public static ITalkEffectStop Create(Aki.TDConfigMgr.Action.Fb.ITalkEffectStop? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkEffectStop
		{
			FbInstance = instance
		};
	}

	public static ITalkEffectStop CreateFromSetValue(ITalkEffectStop_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkEffectStop
		{
			PocoInterface = value
		};
	}

	public new ITalkEffectStop_SetValue ToSetValue()
	{
		return new ITalkEffectStop_SetValue
		{
			Type = Type,
			EffectKeys = EffectKeys,
			DelayTime = DelayTime,
			ImmediatelyDestroy = ImmediatelyDestroy
		};
	}
}
