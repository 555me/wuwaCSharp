using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionEntityDeathT
{
	public List<int> EntityIds { get; set; }

	public IQuestFailedConditionEntityDeathT()
	{
		EntityIds = null;
	}
}
