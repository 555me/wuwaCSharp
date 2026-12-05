using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ILevelAISpline_SetValue
{
	public ESplineType Type;

	public int EntityId;

	public ILevelAiCycleLooply? CycleOption;

	public bool? UsePathFinding;

	public bool? IsPassEveryKeyPoint;

	public List<ILevelAISplinePoint> Points;
}
