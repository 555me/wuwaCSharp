using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerRelativeDistanceT
{
	public ECondition Type { get; set; }

	public int TargetEntityId { get; set; }

	public List<IDistanceRangeT> ValidDistanceRanges { get; set; }

	public ICheckPlayerRelativeDistanceT()
	{
		Type = ECondition.CompareVar;
		TargetEntityId = 0;
		ValidDistanceRanges = null;
	}
}
