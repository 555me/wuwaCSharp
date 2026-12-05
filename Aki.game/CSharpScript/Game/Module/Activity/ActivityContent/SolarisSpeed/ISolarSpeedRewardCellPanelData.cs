namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedRewardCellPanelData
{
	int RewardId { get; set; }

	string TitleTextId { get; set; }

	string ProgressTextId { get; set; }

	string[] ProgressTextArgs { get; set; }

	TItem[] ItemsData { get; set; }

	string ButtonTextId { get; set; }

	bool ButtonActive { get; set; }

	bool RightActive { get; set; }

	bool DoneSpriteActive { get; set; }
}
