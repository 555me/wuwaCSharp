using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraDepthOfField
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraDepthOfField Instance;

	public virtual float? Fstop
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Fstop;
		}
	}

	public virtual float? Distance
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Distance;
		}
	}

	public virtual float? BlurAmount
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.BlurAmount;
		}
	}

	public virtual float? BlurRadius
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.BlurRadius;
		}
	}

	public static ICameraDepthOfField Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraDepthOfField? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraDepthOfField
		{
			Instance = instance.Value
		};
	}
}
