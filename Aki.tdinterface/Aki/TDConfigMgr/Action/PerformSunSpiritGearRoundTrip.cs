using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PerformSunSpiritGearRoundTrip : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PerformSunSpiritGearRoundTrip? FbInstance;

	protected PerformSunSpiritGearRoundTrip_SetValue? PocoInterface;

	public virtual ESunSpiritGearRoundTripType PerformType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformType;
			}
			if (PocoInterface == null)
			{
				return ESunSpiritGearRoundTripType.FlyToGear;
			}
			return PocoInterface.PerformType;
		}
		set
		{
			GetOrCreatePoco().PerformType = value;
		}
	}

	public virtual int SunSpiritGearId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SunSpiritGearId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SunSpiritGearId;
		}
		set
		{
			GetOrCreatePoco().SunSpiritGearId = value;
		}
	}

	private PerformSunSpiritGearRoundTrip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PerformSunSpiritGearRoundTrip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PerformSunSpiritGearRoundTrip_SetValue());
	}

	public static PerformSunSpiritGearRoundTrip Create(Aki.TDConfigMgr.Action.Fb.PerformSunSpiritGearRoundTrip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PerformSunSpiritGearRoundTrip
		{
			FbInstance = instance
		};
	}

	public static PerformSunSpiritGearRoundTrip CreateFromSetValue(PerformSunSpiritGearRoundTrip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PerformSunSpiritGearRoundTrip
		{
			PocoInterface = value
		};
	}

	public PerformSunSpiritGearRoundTrip_SetValue ToSetValue()
	{
		return new PerformSunSpiritGearRoundTrip_SetValue
		{
			PerformType = PerformType,
			SunSpiritGearId = SunSpiritGearId
		};
	}
}
