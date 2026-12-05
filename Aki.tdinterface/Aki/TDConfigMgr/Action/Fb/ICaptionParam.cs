using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICaptionParam
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICaptionParam Instance;

	public virtual float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual float? TotalTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TotalTime;
		}
	}

	public virtual float? IntervalTime
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IntervalTime;
		}
	}

	public static ICaptionParam Create(Aki.UniverseEditor.Interface.Fbs.Action.ICaptionParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICaptionParam
		{
			Instance = instance.Value
		};
	}
}
