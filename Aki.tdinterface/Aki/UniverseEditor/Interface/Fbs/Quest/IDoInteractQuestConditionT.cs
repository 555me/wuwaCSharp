using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDoInteractQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<IAddInteractOptionT> AddOptions { get; set; }

	public IDoInteractQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		AddOptions = null;
	}
}
