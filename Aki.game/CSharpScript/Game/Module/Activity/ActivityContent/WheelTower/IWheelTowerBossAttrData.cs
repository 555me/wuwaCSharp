using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerBossAttrData
{
	string AttrName { get; set; }

	int AttrLevel { get; set; }

	int ElementId { get; set; }

	List<int> TagIdList { get; set; }
}
