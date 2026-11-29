using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckSpringFestivalGameplayCompletedT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TCheckSpringFestivalGameplayTypeUnion GameplayType { get; set; }

	public ICheckSpringFestivalGameplayCompletedT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		GameplayType = null;
	}
}
