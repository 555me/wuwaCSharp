using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraLockParams
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraLockParams? FbInstance;

	protected ICameraLockParams_SetValue? PocoInterface;

	public virtual float RelativeYawHardMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeYawHardMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeYawHardMin;
		}
		set
		{
			GetOrCreatePoco().RelativeYawHardMin = value;
		}
	}

	public virtual float RelativeYawHardMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeYawHardMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeYawHardMax;
		}
		set
		{
			GetOrCreatePoco().RelativeYawHardMax = value;
		}
	}

	public virtual float RelativePitchHardMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativePitchHardMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativePitchHardMin;
		}
		set
		{
			GetOrCreatePoco().RelativePitchHardMin = value;
		}
	}

	public virtual float RelativePitchHardMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativePitchHardMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativePitchHardMax;
		}
		set
		{
			GetOrCreatePoco().RelativePitchHardMax = value;
		}
	}

	public virtual float YawSignAdaptionLockDirection
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YawSignAdaptionLockDirection;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.YawSignAdaptionLockDirection;
		}
		set
		{
			GetOrCreatePoco().YawSignAdaptionLockDirection = value;
		}
	}

	public virtual float RelativeRotationLagYawSpeedMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagYawSpeedMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagYawSpeedMin;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagYawSpeedMin = value;
		}
	}

	public virtual float RelativeRotationLagYawSpeedMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagYawSpeedMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagYawSpeedMax;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagYawSpeedMax = value;
		}
	}

	public virtual float RelativeRotationLagYawAngleRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagYawAngleRange;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagYawAngleRange;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagYawAngleRange = value;
		}
	}

	public virtual float RelativeRotationLagPitchSpeedMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagPitchSpeedMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagPitchSpeedMin;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagPitchSpeedMin = value;
		}
	}

	public virtual float RelativeRotationLagPitchSpeedMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagPitchSpeedMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagPitchSpeedMax;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagPitchSpeedMax = value;
		}
	}

	public virtual float RelativeRotationLagPitchAngleRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagPitchAngleRange;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagPitchAngleRange;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagPitchAngleRange = value;
		}
	}

	public virtual float RelativeRotationLagRatioMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagRatioMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagRatioMin;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagRatioMin = value;
		}
	}

	public virtual float RelativeRotationLagRatioMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagRatioMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagRatioMax;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagRatioMax = value;
		}
	}

	public virtual float RelativeRotationLagDistanceRangeMin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagDistanceRangeMin;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagDistanceRangeMin;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagDistanceRangeMin = value;
		}
	}

	public virtual float RelativeRotationLagDistanceRangeMax
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RelativeRotationLagDistanceRangeMax;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RelativeRotationLagDistanceRangeMax;
		}
		set
		{
			GetOrCreatePoco().RelativeRotationLagDistanceRangeMax = value;
		}
	}

	private ICameraLockParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraLockParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraLockParams_SetValue());
	}

	public static ICameraLockParams Create(Aki.TDConfigMgr.Action.Fb.ICameraLockParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraLockParams
		{
			FbInstance = instance
		};
	}

	public static ICameraLockParams CreateFromSetValue(ICameraLockParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraLockParams
		{
			PocoInterface = value
		};
	}

	public ICameraLockParams_SetValue ToSetValue()
	{
		return new ICameraLockParams_SetValue
		{
			RelativeYawHardMin = RelativeYawHardMin,
			RelativeYawHardMax = RelativeYawHardMax,
			RelativePitchHardMin = RelativePitchHardMin,
			RelativePitchHardMax = RelativePitchHardMax,
			YawSignAdaptionLockDirection = YawSignAdaptionLockDirection,
			RelativeRotationLagYawSpeedMin = RelativeRotationLagYawSpeedMin,
			RelativeRotationLagYawSpeedMax = RelativeRotationLagYawSpeedMax,
			RelativeRotationLagYawAngleRange = RelativeRotationLagYawAngleRange,
			RelativeRotationLagPitchSpeedMin = RelativeRotationLagPitchSpeedMin,
			RelativeRotationLagPitchSpeedMax = RelativeRotationLagPitchSpeedMax,
			RelativeRotationLagPitchAngleRange = RelativeRotationLagPitchAngleRange,
			RelativeRotationLagRatioMin = RelativeRotationLagRatioMin,
			RelativeRotationLagRatioMax = RelativeRotationLagRatioMax,
			RelativeRotationLagDistanceRangeMin = RelativeRotationLagDistanceRangeMin,
			RelativeRotationLagDistanceRangeMax = RelativeRotationLagDistanceRangeMax
		};
	}
}
