using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISuccessConditionSpecificTargetStateT
{
	public ETargetGearGroupSuccessCondition Type { get; set; }

	public List<IEntityStateConditionT> Conditions { get; set; }

	public ISuccessConditionSpecificTargetStateT()
	{
		Type = ETargetGearGroupSuccessCondition.SameSpecificState;
		Conditions = null;
	}
}
