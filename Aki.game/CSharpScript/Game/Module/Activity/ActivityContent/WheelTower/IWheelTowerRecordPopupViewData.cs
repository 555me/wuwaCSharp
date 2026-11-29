using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerRecordPopupViewData
{
	IWheelTowerPopupData BeforeData { get; set; }

	IWheelTowerPopupData AfterData { get; set; }

	bool IsEndless { get; set; }

	int Round { get; set; }

	Action? OnClickConfirm { get; set; }

	Action? OnClickCancel { get; set; }
}
