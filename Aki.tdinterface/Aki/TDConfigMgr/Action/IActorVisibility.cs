using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorVisibility
{
	protected Aki.TDConfigMgr.Action.Fb.IActorVisibility? FbInstance;

	protected IActorVisibility_SetValue? PocoInterface;

	private IActorVisibilityEffectDefault _EffectCache;

	private bool _EffectInited;

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	public virtual EActorVisibilityPlayMode PlayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayMode;
			}
			if (PocoInterface == null)
			{
				return EActorVisibilityPlayMode.FadeIn;
			}
			return PocoInterface.PlayMode;
		}
		set
		{
			GetOrCreatePoco().PlayMode = value;
		}
	}

	public virtual IActorVisibilityEffectDefault Effect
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
				_EffectCache = IActorVisibilityEffectDefault.Create(FbInstance.Effect);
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

	public virtual float? FadeDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeDuration;
			}
			return PocoInterface?.FadeDuration;
		}
		set
		{
			GetOrCreatePoco().FadeDuration = value;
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

	private IActorVisibility_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorVisibility 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorVisibility_SetValue());
	}

	public static IActorVisibility Create(Aki.TDConfigMgr.Action.Fb.IActorVisibility? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorVisibility
		{
			FbInstance = instance
		};
	}

	public static IActorVisibility CreateFromSetValue(IActorVisibility_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorVisibility
		{
			PocoInterface = value
		};
	}

	public IActorVisibility_SetValue ToSetValue()
	{
		return new IActorVisibility_SetValue
		{
			ActorIndex = ActorIndex,
			PlayMode = PlayMode,
			Effect = Effect,
			FadeDuration = FadeDuration,
			DelayTime = DelayTime
		};
	}
}
