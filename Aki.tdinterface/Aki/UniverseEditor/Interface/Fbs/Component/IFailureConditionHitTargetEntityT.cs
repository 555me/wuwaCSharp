using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFailureConditionHitTargetEntityT
{
	public ETargetGearGroupFailureCondition Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IFailureConditionHitTargetEntityT()
	{
		Type = ETargetGearGroupFailureCondition.ArbitraryState;
		EntityIds = null;
	}
}
