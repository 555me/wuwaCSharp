using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorHookConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMotorHookConfig? FbInstance;

	protected IMotorHookConfig_SetValue? PocoInterface;

	private IFaceToTargetMotorInteractConstraint _InteractConstraintCache;

	private bool _InteractConstraintInited;

	private IMotorHookEndDir _HookEndDirCache;

	private bool _HookEndDirInited;

	private IMotorHookAcceleration _MotorHookAccelerationCache;

	private bool _MotorHookAccelerationInited;

	private IMotorHookPerformanceConfig _MotorHookPerformanceConfigCache;

	private bool _MotorHookPerformanceConfigInited;

	public virtual IFaceToTargetMotorInteractConstraint? InteractConstraint
	{
		get
		{
			if (_InteractConstraintInited)
			{
				return _InteractConstraintCache;
			}
			_InteractConstraintInited = true;
			if (FbInstance != null)
			{
				_InteractConstraintCache = IFaceToTargetMotorInteractConstraint.Create(FbInstance.InteractConstraint);
			}
			else
			{
				_InteractConstraintCache = PocoInterface?.InteractConstraint;
			}
			return _InteractConstraintCache;
		}
		set
		{
			GetOrCreatePoco().InteractConstraint = value;
			_InteractConstraintInited = false;
		}
	}

	public virtual float? Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			return PocoInterface?.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float? NonInteractiveInnerRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NonInteractiveInnerRadius;
			}
			return PocoInterface?.NonInteractiveInnerRadius;
		}
		set
		{
			GetOrCreatePoco().NonInteractiveInnerRadius = value;
		}
	}

	public virtual IMotorHookEndDir? HookEndDir
	{
		get
		{
			if (_HookEndDirInited)
			{
				return _HookEndDirCache;
			}
			_HookEndDirInited = true;
			if (FbInstance != null)
			{
				_HookEndDirCache = IMotorHookEndDir.Create(FbInstance.HookEndDir);
			}
			else
			{
				_HookEndDirCache = PocoInterface?.HookEndDir;
			}
			return _HookEndDirCache;
		}
		set
		{
			GetOrCreatePoco().HookEndDir = value;
			_HookEndDirInited = false;
		}
	}

	public virtual IMotorHookAcceleration? MotorHookAcceleration
	{
		get
		{
			if (_MotorHookAccelerationInited)
			{
				return _MotorHookAccelerationCache;
			}
			_MotorHookAccelerationInited = true;
			if (FbInstance != null)
			{
				_MotorHookAccelerationCache = IMotorHookAcceleration.Create(FbInstance.MotorHookAcceleration);
			}
			else
			{
				_MotorHookAccelerationCache = PocoInterface?.MotorHookAcceleration;
			}
			return _MotorHookAccelerationCache;
		}
		set
		{
			GetOrCreatePoco().MotorHookAcceleration = value;
			_MotorHookAccelerationInited = false;
		}
	}

	public virtual IHookLockScreenDetectTypeBase? ScreenDetectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenDetectType;
			}
			return PocoInterface?.ScreenDetectType;
		}
		set
		{
			GetOrCreatePoco().ScreenDetectType = value;
		}
	}

	public virtual bool? AutoExit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoExit;
			}
			return PocoInterface?.AutoExit;
		}
		set
		{
			GetOrCreatePoco().AutoExit = value;
		}
	}

	public virtual IMotorHookPerformanceConfig? MotorHookPerformanceConfig
	{
		get
		{
			if (_MotorHookPerformanceConfigInited)
			{
				return _MotorHookPerformanceConfigCache;
			}
			_MotorHookPerformanceConfigInited = true;
			if (FbInstance != null)
			{
				_MotorHookPerformanceConfigCache = IMotorHookPerformanceConfig.Create(FbInstance.MotorHookPerformanceConfig);
			}
			else
			{
				_MotorHookPerformanceConfigCache = PocoInterface?.MotorHookPerformanceConfig;
			}
			return _MotorHookPerformanceConfigCache;
		}
		set
		{
			GetOrCreatePoco().MotorHookPerformanceConfig = value;
			_MotorHookPerformanceConfigInited = false;
		}
	}

	private IMotorHookConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorHookConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorHookConfig_SetValue());
	}

	public static IMotorHookConfig Create(Aki.TDConfigMgr.Component.Fb.IMotorHookConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorHookConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorHookConfig CreateFromSetValue(IMotorHookConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorHookConfig
		{
			PocoInterface = value
		};
	}

	public IMotorHookConfig_SetValue ToSetValue()
	{
		return new IMotorHookConfig_SetValue
		{
			InteractConstraint = InteractConstraint,
			Radius = Radius,
			NonInteractiveInnerRadius = NonInteractiveInnerRadius,
			HookEndDir = HookEndDir,
			MotorHookAcceleration = MotorHookAcceleration,
			ScreenDetectType = ScreenDetectType,
			AutoExit = AutoExit,
			MotorHookPerformanceConfig = MotorHookPerformanceConfig
		};
	}
}
