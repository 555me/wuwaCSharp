using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithPlayFlow : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithPlayFlow? FbInstance;

	protected new ITeleportTransitionWithPlayFlow_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	private IFadeBackgroundFadeInEffect _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	public virtual IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			if (_FadeInEffectInited)
			{
				return _FadeInEffectCache;
			}
			_FadeInEffectInited = true;
			if (FbInstance != null)
			{
				_FadeInEffectCache = IFadeBackgroundFadeInEffect.Create(FbInstance.FadeInEffect);
			}
			else
			{
				_FadeInEffectCache = PocoInterface?.FadeInEffect;
			}
			return _FadeInEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeInEffect = value;
			_FadeInEffectInited = false;
		}
	}

	public virtual IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			if (_FadeOutEffectInited)
			{
				return _FadeOutEffectCache;
			}
			_FadeOutEffectInited = true;
			if (FbInstance != null)
			{
				_FadeOutEffectCache = IFadeBackgroundFadeOutEffect.Create(FbInstance.FadeOutEffect);
			}
			else
			{
				_FadeOutEffectCache = PocoInterface?.FadeOutEffect;
			}
			return _FadeOutEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutEffect = value;
			_FadeOutEffectInited = false;
		}
	}

	private ITeleportTransitionWithPlayFlow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithPlayFlow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithPlayFlow_SetValue());
	}

	public static ITeleportTransitionWithPlayFlow Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithPlayFlow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithPlayFlow
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithPlayFlow CreateFromSetValue(ITeleportTransitionWithPlayFlow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithPlayFlow
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithPlayFlow_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithPlayFlow_SetValue
		{
			Type = Type,
			Flow = Flow,
			FadeInEffect = FadeInEffect,
			FadeOutEffect = FadeOutEffect
		};
	}
}
