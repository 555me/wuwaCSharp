using System.Collections.Generic;

public interface IHonamiStoryQuickSubType
{
	int SubType { get; set; }

	List<HonamiStoryEquipItemData> ItemList { get; set; }
}
