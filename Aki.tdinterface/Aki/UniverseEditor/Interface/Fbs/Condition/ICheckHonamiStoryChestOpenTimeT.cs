namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryChestOpenTimeT
{
	public ECondition Type { get; set; }

	public EHonamiStoryChestType ChestType { get; set; }

	public ECompare Compare { get; set; }

	public int Time { get; set; }

	public ICheckHonamiStoryChestOpenTimeT()
	{
		Type = ECondition.CompareVar;
		ChestType = EHonamiStoryChestType.CommonChest;
		Compare = ECompare.Eq;
		Time = 0;
	}
}
