using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ITowerDefenseRolePanelData : ISolarSpeedRolePanelData
{
	int BestTitle { get; set; }

	List<ITowerDefenseRoleDescData> DescDataList { get; set; }
}
