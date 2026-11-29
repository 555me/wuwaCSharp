using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityHasSceneItemAttributeTagT
{
	public ECondition Type { get; set; }

	public ECheckEntityPerformanceAttributeType CheckType { get; set; }

	public int EntityId { get; set; }

	public List<int> Tags { get; set; }

	public ICheckEntityHasSceneItemAttributeTagT()
	{
		Type = ECondition.CompareVar;
		CheckType = ECheckEntityPerformanceAttributeType.MatchAll;
		EntityId = 0;
		Tags = null;
	}
}
