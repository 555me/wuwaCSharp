using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IRoleInfo
{
	int RoleId { get; set; }

	int Weapon { get; set; }

	List<int> Phantom { get; set; }
}
