using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveEffect? FbInstance;

	protected RemoveEffect_SetValue? PocoInterface;

	private IRemoveScreenEffect _RemoveEffectConfigCache;

	private bool _RemoveEffectConfigInited;

	public virtual IRemoveScreenEffect RemoveEffectConfig
	{
		get
		{
			if (_RemoveEffectConfigInited)
			{
				return _RemoveEffectConfigCache;
			}
			_RemoveEffectConfigInited = true;
			if (FbInstance != null)
			{
				_RemoveEffectConfigCache = IRemoveScreenEffect.Create(FbInstance.RemoveEffectConfig);
			}
			else
			{
				_RemoveEffectConfigCache = PocoInterface?.RemoveEffectConfig;
			}
			return _RemoveEffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().RemoveEffectConfig = value;
			_RemoveEffectConfigInited = false;
		}
	}

	private RemoveEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveEffect_SetValue());
	}

	public static RemoveEffect Create(Aki.TDConfigMgr.Action.Fb.RemoveEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveEffect
		{
			FbInstance = instance
		};
	}

	public static RemoveEffect CreateFromSetValue(RemoveEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveEffect
		{
			PocoInterface = value
		};
	}

	public RemoveEffect_SetValue ToSetValue()
	{
		return new RemoveEffect_SetValue
		{
			RemoveEffectConfig = RemoveEffectConfig
		};
	}
}
