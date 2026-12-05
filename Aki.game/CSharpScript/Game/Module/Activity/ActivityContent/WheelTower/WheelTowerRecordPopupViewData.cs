using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerRecordPopupViewData : IWheelTowerRecordPopupViewData
{
	public IWheelTowerPopupData BeforeData { get; set; } = new WheelTowerPopupData();

	public IWheelTowerPopupData AfterData { get; set; } = new WheelTowerPopupData();

	public bool IsEndless { get; set; }

	public int Round { get; set; }

	public Action? OnClickConfirm { get; set; }

	public Action? OnClickCancel { get; set; }
}
