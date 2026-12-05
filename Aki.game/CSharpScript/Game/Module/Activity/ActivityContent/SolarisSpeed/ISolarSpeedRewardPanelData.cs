using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedRewardPanelData
{
	List<ISolarSpeedTabCellPanelData> TabDataList { get; set; }

	List<ISolarSpeedRewardCellPanelData> RewardDataList { get; set; }
}
