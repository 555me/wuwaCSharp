using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPlayFlowQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IPlayFlowT Flow { get; set; }

	public IPlayFlowQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Flow = null;
	}
}
