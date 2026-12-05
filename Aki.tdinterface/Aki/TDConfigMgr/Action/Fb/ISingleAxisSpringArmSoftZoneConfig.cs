using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISingleAxisSpringArmSoftZoneConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISingleAxisSpringArmSoftZoneConfig Instance;

	public virtual float? MaxOffsetDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxOffsetDistance;
		}
	}

	public virtual float? MinOffsetDistance
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.MinOffsetDistance;
		}
	}

	public virtual float? MaxInterpolationSpeed
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.MaxInterpolationSpeed;
		}
	}

	public virtual float? MinInterpolationSpeed
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.MinInterpolationSpeed;
		}
	}

	public static ISingleAxisSpringArmSoftZoneConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISingleAxisSpringArmSoftZoneConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISingleAxisSpringArmSoftZoneConfig
		{
			Instance = instance.Value
		};
	}
}
