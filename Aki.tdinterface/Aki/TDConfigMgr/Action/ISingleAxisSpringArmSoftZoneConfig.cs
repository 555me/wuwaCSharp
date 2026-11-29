using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISingleAxisSpringArmSoftZoneConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISingleAxisSpringArmSoftZoneConfig? FbInstance;

	protected ISingleAxisSpringArmSoftZoneConfig_SetValue? PocoInterface;

	public virtual float? MaxOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxOffsetDistance;
			}
			return PocoInterface?.MaxOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().MaxOffsetDistance = value;
		}
	}

	public virtual float? MinOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinOffsetDistance;
			}
			return PocoInterface?.MinOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().MinOffsetDistance = value;
		}
	}

	public virtual float? MaxInterpolationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxInterpolationSpeed;
			}
			return PocoInterface?.MaxInterpolationSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxInterpolationSpeed = value;
		}
	}

	public virtual float? MinInterpolationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinInterpolationSpeed;
			}
			return PocoInterface?.MinInterpolationSpeed;
		}
		set
		{
			GetOrCreatePoco().MinInterpolationSpeed = value;
		}
	}

	private ISingleAxisSpringArmSoftZoneConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISingleAxisSpringArmSoftZoneConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISingleAxisSpringArmSoftZoneConfig_SetValue());
	}

	public static ISingleAxisSpringArmSoftZoneConfig Create(Aki.TDConfigMgr.Action.Fb.ISingleAxisSpringArmSoftZoneConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISingleAxisSpringArmSoftZoneConfig
		{
			FbInstance = instance
		};
	}

	public static ISingleAxisSpringArmSoftZoneConfig CreateFromSetValue(ISingleAxisSpringArmSoftZoneConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISingleAxisSpringArmSoftZoneConfig
		{
			PocoInterface = value
		};
	}

	public ISingleAxisSpringArmSoftZoneConfig_SetValue ToSetValue()
	{
		return new ISingleAxisSpringArmSoftZoneConfig_SetValue
		{
			MaxOffsetDistance = MaxOffsetDistance,
			MinOffsetDistance = MinOffsetDistance,
			MaxInterpolationSpeed = MaxInterpolationSpeed,
			MinInterpolationSpeed = MinInterpolationSpeed
		};
	}
}
