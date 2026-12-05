namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerMedalItemData
{
	int GroupId { get; set; }

	bool? IsLast { get; set; }

	bool? DisableInteract { get; set; }

	bool? HideDetails { get; set; }

	bool HideMedalPnl { get; set; }
}
