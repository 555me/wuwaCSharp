using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class TowerDefenseRolePanelData : SolarSpeedRolePanelData, ITowerDefenseRolePanelData, ISolarSpeedRolePanelData
{
	public int BestTitle { get; set; }

	public List<ITowerDefenseRoleDescData> DescDataList { get; set; }
}
