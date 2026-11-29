namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerMedalItemData : IWheelTowerMedalItemData
{
	public int GroupId { get; set; }

	public bool? IsLast { get; set; }

	public bool? DisableInteract { get; set; }

	public bool? HideDetails { get; set; }

	public bool HideMedalPnl { get; set; }
}
