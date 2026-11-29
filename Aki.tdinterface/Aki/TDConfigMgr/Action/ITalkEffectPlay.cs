using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkEffectPlay : ITalkEffectActionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkEffectPlay? FbInstance;

	protected new ITalkEffectPlay_SetValue? PocoInterface;

	private ITalkCommonEffect _EffectCache;

	private bool _EffectInited;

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

	public virtual ITalkCommonEffect Effect
	{
		get
		{
			if (_EffectInited)
			{
				return _EffectCache;
			}
			_EffectInited = true;
			if (FbInstance != null)
			{
				_EffectCache = ITalkCommonEffect.Create(FbInstance.Effect);
			}
			else
			{
				_EffectCache = PocoInterface?.Effect;
			}
			return _EffectCache;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
			_EffectInited = false;
		}
	}

	public virtual bool? KeepPlay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepPlay;
			}
			return PocoInterface?.KeepPlay;
		}
		set
		{
			GetOrCreatePoco().KeepPlay = value;
		}
	}

	public virtual string? EffectKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectKey;
			}
			return PocoInterface?.EffectKey;
		}
		set
		{
			GetOrCreatePoco().EffectKey = value;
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

	private ITalkEffectPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkEffectPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkEffectPlay_SetValue());
	}

	public static ITalkEffectPlay Create(Aki.TDConfigMgr.Action.Fb.ITalkEffectPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkEffectPlay
		{
			FbInstance = instance
		};
	}

	public static ITalkEffectPlay CreateFromSetValue(ITalkEffectPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkEffectPlay
		{
			PocoInterface = value
		};
	}

	public new ITalkEffectPlay_SetValue ToSetValue()
	{
		return new ITalkEffectPlay_SetValue
		{
			Type = Type,
			Effect = Effect,
			KeepPlay = KeepPlay,
			EffectKey = EffectKey,
			DelayTime = DelayTime
		};
	}
}
