using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckLevelPlayQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<int> LevelPlayIds { get; set; }

	public int CompleteNumber { get; set; }

	public ICheckLevelPlayQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		LevelPlayIds = null;
		CompleteNumber = 0;
	}
}
