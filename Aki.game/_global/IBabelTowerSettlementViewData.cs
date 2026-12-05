using System.Collections.Generic;

public interface IBabelTowerSettlementViewData
{
	int LevelId { get; set; }

	int StarNum { get; set; }

	int PassTime { get; set; }

	long PassDate { get; set; }

	List<int> TeamRoleIdList { get; set; }

	List<int>? BuffIdList { get; set; }

	List<int>? DeTermIdList { get; set; }

	int OldLevelRank { get; set; }

	int NewLevelRank { get; set; }

	int OldTotalRank { get; set; }

	int NewTotalRank { get; set; }
}
