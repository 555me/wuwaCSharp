using System;

public class ShipTowerBuffViewParams
{
	public int? BuffId;

	public int? StageId;

	public EShipTowerBuffOperationType? OperationType;

	public ShipTowerTeamData? TeamData;

	public Action<ShipTowerBuffData, ShipTowerTeamData?>? OnUseBuff;
}
