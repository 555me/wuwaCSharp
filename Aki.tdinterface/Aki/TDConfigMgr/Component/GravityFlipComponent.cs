using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class GravityFlipComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.GravityFlipComponent? FbInstance;

	protected new GravityFlipComponent_SetValue? PocoInterface;

	private List<IGravityFlipConfig> _ConfigCache;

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

	public virtual List<IGravityFlipConfig> Config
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
				List<Aki.TDConfigMgr.Component.Fb.IGravityFlipConfig> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IGravityFlipConfig>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IGravityFlipConfig.Create(config[i]));
					}
				}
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

	public virtual EGravityFlipType DefaultGravity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultGravity;
			}
			if (PocoInterface == null)
			{
				return (EGravityFlipType)0;
			}
			return PocoInterface.DefaultGravity;
		}
		set
		{
			GetOrCreatePoco().DefaultGravity = value;
		}
	}

	private GravityFlipComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GravityFlipComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GravityFlipComponent_SetValue());
	}

	public static GravityFlipComponent Create(Aki.TDConfigMgr.Component.Fb.GravityFlipComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GravityFlipComponent
		{
			FbInstance = instance
		};
	}

	public static GravityFlipComponent CreateFromSetValue(GravityFlipComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GravityFlipComponent
		{
			PocoInterface = value
		};
	}

	public new GravityFlipComponent_SetValue ToSetValue()
	{
		return new GravityFlipComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config,
			DefaultGravity = DefaultGravity
		};
	}
}
