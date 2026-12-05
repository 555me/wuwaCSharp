namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedRewardCellPanelData : ISolarSpeedRewardCellPanelData
{
	public int RewardId { get; set; }

	public string TitleTextId { get; set; }

	public string ProgressTextId { get; set; }

	public string[] ProgressTextArgs { get; set; }

	public TItem[] ItemsData { get; set; }

	public string ButtonTextId { get; set; }

	public bool ButtonActive { get; set; }

	public bool RightActive { get; set; }

	public bool DoneSpriteActive { get; set; }
}
