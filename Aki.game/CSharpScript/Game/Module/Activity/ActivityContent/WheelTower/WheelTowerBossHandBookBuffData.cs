using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerBossHandBookBuffData : IWheelTowerBossHandBookBuffData
{
	public int Round { get; set; }

	public List<int> BuffIdList { get; set; } = new List<int>();

	public bool IsActivate { get; set; }
}
