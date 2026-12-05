using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerSettlementViewButtonData
{
	string Name { get; set; }

	Action OnClick { get; set; }

	EConfirmBoxConfigId? ConfirmBoxId { get; set; }
}
