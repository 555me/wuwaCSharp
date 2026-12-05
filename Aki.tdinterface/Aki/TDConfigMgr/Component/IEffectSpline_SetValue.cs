using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IEffectSpline_SetValue
{
	public ESplineType Type;

	public string Effect;

	public IEffectSplineCreationMode CreateOption;

	public List<ICommonSplinePoint> Points;
}
