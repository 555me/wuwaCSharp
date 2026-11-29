namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAlertAreaConditionT
{
	public EDisableAlertAreaCondition Type { get; set; }

	public IDisableAlertAreaConditionT()
	{
		Type = EDisableAlertAreaCondition.DungeonCondition;
	}
}
