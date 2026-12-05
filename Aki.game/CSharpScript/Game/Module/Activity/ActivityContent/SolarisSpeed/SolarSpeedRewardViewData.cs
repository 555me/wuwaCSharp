namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRewardViewData : ISolarSpeedRewardViewData
{
	public string TitleTextId { get; set; }

	public string TitleIconPath { get; set; }

	public string Score { get; set; }

	public ISolarSpeedRewardPanelData RewardPanelData { get; set; }
}
