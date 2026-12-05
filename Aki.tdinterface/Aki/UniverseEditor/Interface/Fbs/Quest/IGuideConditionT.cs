using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGuideConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int GuideGroupId { get; set; }

	public IGuideConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		GuideGroupId = 0;
	}
}
