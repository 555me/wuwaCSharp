namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedRewardViewData
{
	string TitleTextId { get; set; }

	string TitleIconPath { get; set; }

	string Score { get; set; }

	ISolarSpeedRewardPanelData RewardPanelData { get; set; }
}
