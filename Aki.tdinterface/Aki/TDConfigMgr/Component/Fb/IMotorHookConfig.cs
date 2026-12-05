using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorHookConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookConfig Instance;

	private IFaceToTargetMotorInteractConstraint? _InteractConstraintCache;

	private bool _InteractConstraintInited;

	private IMotorHookEndDir? _HookEndDirCache;

	private bool _HookEndDirInited;

	private IMotorHookAcceleration? _MotorHookAccelerationCache;

	private bool _MotorHookAccelerationInited;

	private Aki.TDConfigMgr.Component.IHookLockScreenDetectTypeBase _ScreenDetectTypeCache;

	private bool _ScreenDetectTypeInited;

	private IMotorHookPerformanceConfig? _MotorHookPerformanceConfigCache;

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
			_InteractConstraintCache = IFaceToTargetMotorInteractConstraint.Create(Instance.InteractConstraint);
			return _InteractConstraintCache;
		}
	}

	public virtual float? Radius
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Radius;
		}
	}

	public virtual float? NonInteractiveInnerRadius
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.NonInteractiveInnerRadius;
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
			_HookEndDirCache = IMotorHookEndDir.Create(Instance.HookEndDir);
			return _HookEndDirCache;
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
			_MotorHookAccelerationCache = IMotorHookAcceleration.Create(Instance.MotorHookAcceleration);
			return _MotorHookAccelerationCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IHookLockScreenDetectTypeBase ScreenDetectType
	{
		get
		{
			if (_ScreenDetectTypeInited)
			{
				return _ScreenDetectTypeCache;
			}
			_ScreenDetectTypeInited = true;
			_ScreenDetectTypeCache = ComponentReadHelper.ReadIMotorHookConfig_ScreenDetectType(Instance);
			return _ScreenDetectTypeCache;
		}
	}

	public virtual bool? AutoExit
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.AutoExit;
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
			_MotorHookPerformanceConfigCache = IMotorHookPerformanceConfig.Create(Instance.MotorHookPerformanceConfig);
			return _MotorHookPerformanceConfigCache;
		}
	}

	public static IMotorHookConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorHookConfig
		{
			Instance = instance.Value
		};
	}
}
