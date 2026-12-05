using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechHookAcceleration
{
	protected Aki.TDConfigMgr.Component.Fb.IMechHookAcceleration? FbInstance;

	protected IMechHookAcceleration_SetValue? PocoInterface;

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

	private IMechHookAcceleration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechHookAcceleration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechHookAcceleration_SetValue());
	}

	public static IMechHookAcceleration Create(Aki.TDConfigMgr.Component.Fb.IMechHookAcceleration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechHookAcceleration
		{
			FbInstance = instance
		};
	}

	public static IMechHookAcceleration CreateFromSetValue(IMechHookAcceleration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechHookAcceleration
		{
			PocoInterface = value
		};
	}

	public IMechHookAcceleration_SetValue ToSetValue()
	{
		return new IMechHookAcceleration_SetValue
		{
			MaxSpeed = MaxSpeed,
			SpeedSampleCurve = SpeedSampleCurve
		};
	}
}
