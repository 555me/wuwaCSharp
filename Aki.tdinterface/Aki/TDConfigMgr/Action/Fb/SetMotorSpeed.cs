using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetMotorSpeed : ActionParams
{
	private ISetMotorSpeed Instance;

	private IMotorConstraintConfig? _MotorConstraintCache;

	private bool _MotorConstraintInited;

	private ISetMotorSpeedTargetSpeed? _SpeedConfigCache;

	private bool _SpeedConfigInited;

	public virtual IMotorConstraintConfig? MotorConstraint
	{
		get
		{
			if (_MotorConstraintInited)
			{
				return _MotorConstraintCache;
			}
			_MotorConstraintInited = true;
			_MotorConstraintCache = IMotorConstraintConfig.Create(Instance.MotorConstraint);
			return _MotorConstraintCache;
		}
	}

	public virtual ISetMotorSpeedTargetSpeed SpeedConfig
	{
		get
		{
			if (_SpeedConfigInited)
			{
				return _SpeedConfigCache;
			}
			_SpeedConfigInited = true;
			_SpeedConfigCache = ISetMotorSpeedTargetSpeed.Create(Instance.SpeedConfig);
			return _SpeedConfigCache;
		}
	}

	public static SetMotorSpeed Create(ISetMotorSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetMotorSpeed
		{
			Instance = instance.Value
		};
	}
}
