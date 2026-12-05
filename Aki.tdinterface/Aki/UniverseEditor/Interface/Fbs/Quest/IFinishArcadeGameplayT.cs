using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishArcadeGameplayT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TArcadeGameplayUnion ArcadeGameplay { get; set; }

	public IFinishArcadeGameplayT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		ArcadeGameplay = null;
	}
}
