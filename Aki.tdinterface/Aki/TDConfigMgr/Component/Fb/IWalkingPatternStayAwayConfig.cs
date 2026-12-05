using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWalkingPatternStayAwayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWalkingPatternStayAwayConfig Instance;

	public virtual int SplineDistance => Instance.SplineDistance;

	public virtual int? StayAwayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StayAwayTime;
		}
	}

	public static IWalkingPatternStayAwayConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IWalkingPatternStayAwayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWalkingPatternStayAwayConfig
		{
			Instance = instance.Value
		};
	}
}
