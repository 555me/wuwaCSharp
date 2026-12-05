using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitTimeScaleRatio
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitTimeScaleRatio Instance;

	public virtual float TimeRatio => Instance.TimeRatio;

	public virtual float? MaxExtraTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxExtraTime;
		}
	}

	public virtual float ValueRatio => Instance.ValueRatio;

	public static IHitTimeScaleRatio Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitTimeScaleRatio? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitTimeScaleRatio
		{
			Instance = instance.Value
		};
	}
}
