using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckInRangeProperlyConditionT
{
	public ECondition Type { get; set; }

	public List<int> RangeEntities { get; set; }

	public bool InRange { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckInRangeProperlyConditionT()
	{
		Type = ECondition.CompareVar;
		RangeEntities = null;
		InRange = false;
		OnlinePlayerConditionTargetOption = null;
	}
}
