using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RotatorComponent2 : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RotatorComponent2? FbInstance;

	protected new RotatorComponent2_SetValue? PocoInterface;

	private List<IStateRotationConfig> _ConfigCache;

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

	public virtual List<IStateRotationConfig> Config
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
				List<Aki.TDConfigMgr.Component.Fb.IStateRotationConfig> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IStateRotationConfig>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IStateRotationConfig.Create(config[i]));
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

	private RotatorComponent2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RotatorComponent2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RotatorComponent2_SetValue());
	}

	public static RotatorComponent2 Create(Aki.TDConfigMgr.Component.Fb.RotatorComponent2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RotatorComponent2
		{
			FbInstance = instance
		};
	}

	public static RotatorComponent2 CreateFromSetValue(RotatorComponent2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RotatorComponent2
		{
			PocoInterface = value
		};
	}

	public new RotatorComponent2_SetValue ToSetValue()
	{
		return new RotatorComponent2_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
