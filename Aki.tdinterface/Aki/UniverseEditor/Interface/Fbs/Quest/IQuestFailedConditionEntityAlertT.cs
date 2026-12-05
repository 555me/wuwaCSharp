using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionEntityAlertT
{
	public List<int> EntityIds { get; set; }

	public IQuestFailedConditionEntityAlertT()
	{
		EntityIds = null;
	}
}
