namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryGetItemT
{
	public ECondition Type { get; set; }

	public int ItemId { get; set; }

	public ICheckHonamiStoryGetItemT()
	{
		Type = ECondition.CompareVar;
		ItemId = 0;
	}
}
