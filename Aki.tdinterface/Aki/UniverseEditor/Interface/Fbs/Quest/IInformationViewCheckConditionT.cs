using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationViewCheckConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int InformationViewId { get; set; }

	public IInformationViewCheckConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		InformationViewId = 0;
	}
}
