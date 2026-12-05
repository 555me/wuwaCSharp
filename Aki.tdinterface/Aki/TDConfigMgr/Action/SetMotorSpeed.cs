using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetMotorSpeed : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetMotorSpeed? FbInstance;

	protected SetMotorSpeed_SetValue? PocoInterface;

	private IMotorConstraintConfig _MotorConstraintCache;

	private bool _MotorConstraintInited;

	private ISetMotorSpeedTargetSpeed _SpeedConfigCache;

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
			if (FbInstance != null)
			{
				_MotorConstraintCache = IMotorConstraintConfig.Create(FbInstance.MotorConstraint);
			}
			else
			{
				_MotorConstraintCache = PocoInterface?.MotorConstraint;
			}
			return _MotorConstraintCache;
		}
		set
		{
			GetOrCreatePoco().MotorConstraint = value;
			_MotorConstraintInited = false;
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
			if (FbInstance != null)
			{
				_SpeedConfigCache = ISetMotorSpeedTargetSpeed.Create(FbInstance.SpeedConfig);
			}
			else
			{
				_SpeedConfigCache = PocoInterface?.SpeedConfig;
			}
			return _SpeedConfigCache;
		}
		set
		{
			GetOrCreatePoco().SpeedConfig = value;
			_SpeedConfigInited = false;
		}
	}

	private SetMotorSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetMotorSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetMotorSpeed_SetValue());
	}

	public static SetMotorSpeed Create(Aki.TDConfigMgr.Action.Fb.SetMotorSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetMotorSpeed
		{
			FbInstance = instance
		};
	}

	public static SetMotorSpeed CreateFromSetValue(SetMotorSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetMotorSpeed
		{
			PocoInterface = value
		};
	}

	public SetMotorSpeed_SetValue ToSetValue()
	{
		return new SetMotorSpeed_SetValue
		{
			MotorConstraint = MotorConstraint,
			SpeedConfig = SpeedConfig
		};
	}
}
