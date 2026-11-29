using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckUiGameQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<TUiGameUnion> GameplayConfigs { get; set; }

	public ICheckUiGameQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		GameplayConfigs = null;
	}
}
