namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryTowerCompleteT
{
	public ECondition Type { get; set; }

	public int ActivityId { get; set; }

	public int Floor { get; set; }

	public ICheckHonamiStoryTowerCompleteT()
	{
		Type = ECondition.CompareVar;
		ActivityId = 0;
		Floor = 0;
	}
}
