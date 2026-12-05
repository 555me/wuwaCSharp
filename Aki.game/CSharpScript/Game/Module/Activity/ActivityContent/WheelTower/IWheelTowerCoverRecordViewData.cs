using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerCoverRecordViewData
{
	IWheelTowerCoverRecordData BeforeData { get; set; }

	IWheelTowerCoverRecordData AfterData { get; set; }

	int TeamNum { get; set; }

	bool IsEndless { get; set; }

	Action? OnClickConfirm { get; set; }

	Action? OnClickCancel { get; set; }
}
