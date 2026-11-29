namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryEquipItemT
{
	public ECondition Type { get; set; }

	public int ItemId { get; set; }

	public int Count { get; set; }

	public ICheckHonamiStoryEquipItemT()
	{
		Type = ECondition.CompareVar;
		ItemId = 0;
		Count = 0;
	}
}
