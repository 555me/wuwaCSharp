using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseItemConditionT
{
	public int ItemId { get; set; }

	public int Count { get; set; }

	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IUseItemConditionT()
	{
		ItemId = 0;
		Count = 0;
		Type = EChildQuest.DoInteract;
		PreConditions = null;
	}
}
