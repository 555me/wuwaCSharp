using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerResultViewButtonData
{
	string Name { get; set; }

	Action OnClick { get; set; }

	EConfirmBoxConfigId? ConfirmBoxId { get; set; }
}
