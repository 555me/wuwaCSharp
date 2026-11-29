using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionEntityStateT
{
	public List<IEntityStateConditionT> Conditions { get; set; }

	public IQuestFailedConditionEntityStateT()
	{
		Conditions = null;
	}
}
