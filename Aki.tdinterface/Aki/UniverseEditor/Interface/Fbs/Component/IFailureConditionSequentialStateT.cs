using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFailureConditionSequentialStateT
{
	public ETargetGearGroupFailureCondition Type { get; set; }

	public List<int> Order { get; set; }

	public IFailureConditionSequentialStateT()
	{
		Type = ETargetGearGroupFailureCondition.ArbitraryState;
		Order = null;
	}
}
