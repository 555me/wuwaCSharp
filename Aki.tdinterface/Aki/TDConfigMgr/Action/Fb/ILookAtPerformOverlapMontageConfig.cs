using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILookAtPerformOverlapMontageConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILookAtPerformOverlapMontageConfig Instance;

	public virtual float? OverlapMontageLoopDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OverlapMontageLoopDuration;
		}
	}

	public virtual int? OverlapMontageRepeatTimes
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.OverlapMontageRepeatTimes;
		}
	}

	public static ILookAtPerformOverlapMontageConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILookAtPerformOverlapMontageConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtPerformOverlapMontageConfig
		{
			Instance = instance.Value
		};
	}
}
