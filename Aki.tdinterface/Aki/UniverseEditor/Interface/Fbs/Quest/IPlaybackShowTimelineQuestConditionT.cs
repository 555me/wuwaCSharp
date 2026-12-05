using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPlaybackShowTimelineQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public string ShowTimelineFileName { get; set; }

	public IPlaybackShowTimelineQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		ShowTimelineFileName = null;
	}
}
