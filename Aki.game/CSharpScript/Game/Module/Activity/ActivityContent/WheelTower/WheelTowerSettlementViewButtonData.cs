using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerSettlementViewButtonData : IWheelTowerSettlementViewButtonData
{
	public string Name { get; set; } = string.Empty;

	public Action OnClick { get; set; } = () =>
	{
	};

	public EConfirmBoxConfigId? ConfirmBoxId { get; set; }
}
