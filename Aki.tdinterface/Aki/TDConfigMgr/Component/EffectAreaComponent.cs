using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EffectAreaComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EffectAreaComponent? FbInstance;

	protected new EffectAreaComponent_SetValue? PocoInterface;

	private IBuffArea _ConfigCache;

	private bool _ConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IBuffArea Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				_ConfigCache = IBuffArea.Create(FbInstance.Config);
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private EffectAreaComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EffectAreaComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EffectAreaComponent_SetValue());
	}

	public static EffectAreaComponent Create(Aki.TDConfigMgr.Component.Fb.EffectAreaComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EffectAreaComponent
		{
			FbInstance = instance
		};
	}

	public static EffectAreaComponent CreateFromSetValue(EffectAreaComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EffectAreaComponent
		{
			PocoInterface = value
		};
	}

	public new EffectAreaComponent_SetValue ToSetValue()
	{
		return new EffectAreaComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
