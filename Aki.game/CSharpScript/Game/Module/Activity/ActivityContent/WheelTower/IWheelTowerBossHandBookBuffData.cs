using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerBossHandBookBuffData
{
	int Round { get; set; }

	List<int> BuffIdList { get; set; }

	bool IsActivate { get; set; }
}
