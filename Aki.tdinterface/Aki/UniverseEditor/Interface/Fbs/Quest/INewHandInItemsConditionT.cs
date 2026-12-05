using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INewHandInItemsConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public INewHandInItemsProjectionMachineT HandIn { get; set; }

	public INewHandInItemsConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		HandIn = null;
	}
}
