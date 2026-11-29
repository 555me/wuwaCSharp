using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerBossAttrData : IWheelTowerBossAttrData
{
	public string AttrName { get; set; } = string.Empty;

	public int AttrLevel { get; set; }

	public int ElementId { get; set; }

	public List<int> TagIdList { get; set; } = new List<int>();
}
