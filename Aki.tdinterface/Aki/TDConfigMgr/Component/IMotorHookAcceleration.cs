using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorHookAcceleration
{
	protected Aki.TDConfigMgr.Component.Fb.IMotorHookAcceleration? FbInstance;

	protected IMotorHookAcceleration_SetValue? PocoInterface;

	public virtual int MaxSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxSpeed = value;
		}
	}

	public virtual string SpeedSampleCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpeedSampleCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SpeedSampleCurve;
		}
		set
		{
			GetOrCreatePoco().SpeedSampleCurve = value;
		}
	}

	private IMotorHookAcceleration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorHookAcceleration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorHookAcceleration_SetValue());
	}

	public static IMotorHookAcceleration Create(Aki.TDConfigMgr.Component.Fb.IMotorHookAcceleration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorHookAcceleration
		{
			FbInstance = instance
		};
	}

	public static IMotorHookAcceleration CreateFromSetValue(IMotorHookAcceleration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorHookAcceleration
		{
			PocoInterface = value
		};
	}

	public IMotorHookAcceleration_SetValue ToSetValue()
	{
		return new IMotorHookAcceleration_SetValue
		{
			MaxSpeed = MaxSpeed,
			SpeedSampleCurve = SpeedSampleCurve
		};
	}
}
