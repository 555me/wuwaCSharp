using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFanStateEffect
{
	protected Aki.TDConfigMgr.Component.Fb.IFanStateEffect? FbInstance;

	protected IFanStateEffect_SetValue? PocoInterface;

	private IFanEffectConfig _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual IFanEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			if (FbInstance != null)
			{
				_EffectConfigCache = IFanEffectConfig.Create(FbInstance.EffectConfig);
			}
			else
			{
				_EffectConfigCache = PocoInterface?.EffectConfig;
			}
			return _EffectConfigCache;
		}
		set
		{
			GetOrCreatePoco().EffectConfig = value;
			_EffectConfigInited = false;
		}
	}

	private IFanStateEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFanStateEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFanStateEffect_SetValue());
	}

	public static IFanStateEffect Create(Aki.TDConfigMgr.Component.Fb.IFanStateEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFanStateEffect
		{
			FbInstance = instance
		};
	}

	public static IFanStateEffect CreateFromSetValue(IFanStateEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFanStateEffect
		{
			PocoInterface = value
		};
	}

	public IFanStateEffect_SetValue ToSetValue()
	{
		return new IFanStateEffect_SetValue
		{
			EntityState = EntityState,
			EffectConfig = EffectConfig
		};
	}
}
