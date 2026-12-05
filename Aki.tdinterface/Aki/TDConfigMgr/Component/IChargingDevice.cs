using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChargingDevice : IProgressBarControl
{
	protected new Aki.TDConfigMgr.Component.Fb.IChargingDevice? FbInstance;

	protected new IChargingDevice_SetValue? PocoInterface;

	public override EProgressBarControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int MaxValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxValue;
		}
		set
		{
			GetOrCreatePoco().MaxValue = value;
		}
	}

	public override int InitValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitValue;
		}
		set
		{
			GetOrCreatePoco().InitValue = value;
		}
	}

	public override int? ProgressPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressPerformanceAttribute;
			}
			return PocoInterface?.ProgressPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().ProgressPerformanceAttribute = value;
		}
	}

	public virtual int IncreaseSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IncreaseSpeed;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.IncreaseSpeed;
		}
		set
		{
			GetOrCreatePoco().IncreaseSpeed = value;
		}
	}

	public virtual int HitExtraValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitExtraValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HitExtraValue;
		}
		set
		{
			GetOrCreatePoco().HitExtraValue = value;
		}
	}

	private IChargingDevice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChargingDevice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChargingDevice_SetValue());
	}

	public static IChargingDevice Create(Aki.TDConfigMgr.Component.Fb.IChargingDevice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChargingDevice
		{
			FbInstance = instance
		};
	}

	public static IChargingDevice CreateFromSetValue(IChargingDevice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChargingDevice
		{
			PocoInterface = value
		};
	}

	public new IChargingDevice_SetValue ToSetValue()
	{
		return new IChargingDevice_SetValue
		{
			Type = Type,
			MaxValue = MaxValue,
			InitValue = InitValue,
			ProgressPerformanceAttribute = ProgressPerformanceAttribute,
			IncreaseSpeed = IncreaseSpeed,
			HitExtraValue = HitExtraValue
		};
	}
}
