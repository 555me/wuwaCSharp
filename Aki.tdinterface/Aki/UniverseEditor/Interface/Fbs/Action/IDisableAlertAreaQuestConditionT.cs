namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAlertAreaQuestConditionT
{
	public EDisableAlertAreaCondition Type { get; set; }

	public int RelatedQuestId { get; set; }

	public IDisableAlertAreaQuestConditionT()
	{
		Type = EDisableAlertAreaCondition.DungeonCondition;
		RelatedQuestId = 0;
	}
}
