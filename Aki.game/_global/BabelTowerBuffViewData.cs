using System.Collections.Generic;

public class BabelTowerBuffViewData : IBabelTowerBuffViewData
{
	public List<IBabelTowerBuffItemData> BuffDataList { get; set; }

	public List<IBabelTowerBuffItemData> DeTermDataList { get; set; }
}
