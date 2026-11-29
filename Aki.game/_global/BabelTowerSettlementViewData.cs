using System.Collections.Generic;

public class BabelTowerSettlementViewData : IBabelTowerSettlementViewData
{
	public int LevelId { get; set; }

	public int StarNum { get; set; }

	public int PassTime { get; set; }

	public long PassDate { get; set; }

	public List<int> TeamRoleIdList { get; set; }

	public List<int>? BuffIdList { get; set; }

	public List<int>? DeTermIdList { get; set; }

	public int OldLevelRank { get; set; }

	public int NewLevelRank { get; set; }

	public int OldTotalRank { get; set; }

	public int NewTotalRank { get; set; }
}
