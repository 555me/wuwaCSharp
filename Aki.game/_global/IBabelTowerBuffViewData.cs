using System.Collections.Generic;

public interface IBabelTowerBuffViewData
{
	List<IBabelTowerBuffItemData> BuffDataList { get; set; }

	List<IBabelTowerBuffItemData> DeTermDataList { get; set; }
}
