using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRotationConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IStateRotationConfig? FbInstance;

	protected IStateRotationConfig_SetValue? PocoInterface;

	private IStartRotationConfig _StartRotationConfigCache;

	private bool _StartRotationConfigInited;

	private List<IRotationConfig>? _RotationConfigCache;

	private bool _RotationConfigInited;

	private List<IKeyRotatorConfig>? _KeyRotatorConfigCache;

	private bool _KeyRotatorConfigInited;

	private List<IAxisAngleMethodConfig>? _AxisAngleMethodConfigCache;

	private bool _AxisAngleMethodConfigInited;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual bool IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual IStartRotationConfig? StartRotationConfig
	{
		get
		{
			if (_StartRotationConfigInited)
			{
				return _StartRotationConfigCache;
			}
			_StartRotationConfigInited = true;
			if (FbInstance != null)
			{
				_StartRotationConfigCache = IStartRotationConfig.Create(FbInstance.StartRotationConfig);
			}
			else
			{
				_StartRotationConfigCache = PocoInterface?.StartRotationConfig;
			}
			return _StartRotationConfigCache;
		}
		set
		{
			GetOrCreatePoco().StartRotationConfig = value;
			_StartRotationConfigInited = false;
		}
	}

	public virtual string? RotatePoint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotatePoint;
			}
			return PocoInterface?.RotatePoint;
		}
		set
		{
			GetOrCreatePoco().RotatePoint = value;
		}
	}

	public virtual List<IRotationConfig>? RotationConfig
	{
		get
		{
			if (_RotationConfigInited)
			{
				return _RotationConfigCache;
			}
			_RotationConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IRotationConfig> rotationConfig = FbInstance.RotationConfig;
				if (rotationConfig != null)
				{
					_RotationConfigCache = new List<IRotationConfig>(rotationConfig.Count);
					for (int i = 0; i < rotationConfig.Count; i++)
					{
						_RotationConfigCache.Add(IRotationConfig.Create(rotationConfig[i]));
					}
				}
			}
			else
			{
				_RotationConfigCache = PocoInterface?.RotationConfig;
			}
			return _RotationConfigCache;
		}
		set
		{
			GetOrCreatePoco().RotationConfig = value;
			_RotationConfigInited = false;
		}
	}

	public virtual List<IKeyRotatorConfig>? KeyRotatorConfig
	{
		get
		{
			if (_KeyRotatorConfigInited)
			{
				return _KeyRotatorConfigCache;
			}
			_KeyRotatorConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IKeyRotatorConfig> keyRotatorConfig = FbInstance.KeyRotatorConfig;
				if (keyRotatorConfig != null)
				{
					_KeyRotatorConfigCache = new List<IKeyRotatorConfig>(keyRotatorConfig.Count);
					for (int i = 0; i < keyRotatorConfig.Count; i++)
					{
						_KeyRotatorConfigCache.Add(IKeyRotatorConfig.Create(keyRotatorConfig[i]));
					}
				}
			}
			else
			{
				_KeyRotatorConfigCache = PocoInterface?.KeyRotatorConfig;
			}
			return _KeyRotatorConfigCache;
		}
		set
		{
			GetOrCreatePoco().KeyRotatorConfig = value;
			_KeyRotatorConfigInited = false;
		}
	}

	public virtual List<IAxisAngleMethodConfig>? AxisAngleMethodConfig
	{
		get
		{
			if (_AxisAngleMethodConfigInited)
			{
				return _AxisAngleMethodConfigCache;
			}
			_AxisAngleMethodConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IAxisAngleMethodConfig> axisAngleMethodConfig = FbInstance.AxisAngleMethodConfig;
				if (axisAngleMethodConfig != null)
				{
					_AxisAngleMethodConfigCache = new List<IAxisAngleMethodConfig>(axisAngleMethodConfig.Count);
					for (int i = 0; i < axisAngleMethodConfig.Count; i++)
					{
						_AxisAngleMethodConfigCache.Add(IAxisAngleMethodConfig.Create(axisAngleMethodConfig[i]));
					}
				}
			}
			else
			{
				_AxisAngleMethodConfigCache = PocoInterface?.AxisAngleMethodConfig;
			}
			return _AxisAngleMethodConfigCache;
		}
		set
		{
			GetOrCreatePoco().AxisAngleMethodConfig = value;
			_AxisAngleMethodConfigInited = false;
		}
	}

	public virtual bool? KeepLastRotation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepLastRotation;
			}
			return PocoInterface?.KeepLastRotation;
		}
		set
		{
			GetOrCreatePoco().KeepLastRotation = value;
		}
	}

	private IStateRotationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRotationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRotationConfig_SetValue());
	}

	public static IStateRotationConfig Create(Aki.TDConfigMgr.Component.Fb.IStateRotationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRotationConfig
		{
			FbInstance = instance
		};
	}

	public static IStateRotationConfig CreateFromSetValue(IStateRotationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRotationConfig
		{
			PocoInterface = value
		};
	}

	public IStateRotationConfig_SetValue ToSetValue()
	{
		return new IStateRotationConfig_SetValue
		{
			State = State,
			IsLoop = IsLoop,
			StartRotationConfig = StartRotationConfig,
			RotatePoint = RotatePoint,
			RotationConfig = RotationConfig,
			KeyRotatorConfig = KeyRotatorConfig,
			AxisAngleMethodConfig = AxisAngleMethodConfig,
			KeepLastRotation = KeepLastRotation
		};
	}
}
