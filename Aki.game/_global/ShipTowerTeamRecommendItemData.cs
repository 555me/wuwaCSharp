using System.Collections.Generic;

public class ShipTowerTeamRecommendItemData
{
	public required List<ShipTowerMediumItemData> RoleIdList1;

	public required List<ShipTowerMediumItemData> RoleIdList2;

	public required int Buff1;

	public required int Buff2;

	public required int UseRate;

	public required string Name;

	public ShipTowerStageData? StageData;
}
