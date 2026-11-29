using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRewardPanelData : ISolarSpeedRewardPanelData
{
	public List<ISolarSpeedTabCellPanelData> TabDataList { get; set; }

	public List<ISolarSpeedRewardCellPanelData> RewardDataList { get; set; }
}
