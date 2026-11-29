using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerCoverRecordViewData : IWheelTowerCoverRecordViewData
{
	public IWheelTowerCoverRecordData BeforeData { get; set; } = new WheelTowerCoverRecordData();

	public IWheelTowerCoverRecordData AfterData { get; set; } = new WheelTowerCoverRecordData();

	public int TeamNum { get; set; }

	public bool IsEndless { get; set; }

	public Action? OnClickConfirm { get; set; }

	public Action? OnClickCancel { get; set; }
}
