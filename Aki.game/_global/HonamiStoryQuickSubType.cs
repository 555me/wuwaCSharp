using System.Collections.Generic;

public class HonamiStoryQuickSubType : IHonamiStoryQuickSubType
{
	public int SubType { get; set; }

	public List<HonamiStoryEquipItemData> ItemList { get; set; } = new List<HonamiStoryEquipItemData>();
}
