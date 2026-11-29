namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAlertAreaDungeonConditionT
{
	public EDisableAlertAreaCondition Type { get; set; }

	public int RelatedDungeonId { get; set; }

	public IDisableAlertAreaDungeonConditionT()
	{
		Type = EDisableAlertAreaCondition.DungeonCondition;
		RelatedDungeonId = 0;
	}
}
