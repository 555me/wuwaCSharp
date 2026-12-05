using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IContinuesVariableSpeedMovementSpline_SetValue
{
	public ESplineType Type;

	public int? TransitionSpeed;

	public ITimePathConfig? EntireTimePathConfig;

	public EMoveCircleMode? CircleMode;

	public List<IContinuesVariableSpeedSplinePoint> Points;
}
