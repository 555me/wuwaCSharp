using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class RoleInfo : IRoleInfo
{
	public int RoleId { get; set; }

	public int Weapon { get; set; }

	public List<int> Phantom { get; set; } = new List<int>();
}
