using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerAssistanceBurnRecord
{
	public int BuffId { get; set; }

	public List<int> RoleIdList { get; set; } = new List<int>();

	public bool IsFull => RoleIdList.Count >= 3;

	public bool IsValid
	{
		get
		{
			if (BuffId > 0)
			{
				return IsFull;
			}
			return false;
		}
	}
}
