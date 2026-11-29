using System.Collections.Generic;

public interface IPinballSettleResultViewParam
{
	int LevelId { get; set; }

	EPinballLevelShowType LevelType { get; set; }

	bool IsWin { get; set; }

	int MostValuablePlayerRoleId { get; set; }

	Dictionary<int, float> Roles { get; set; }

	bool[] StarInfo { get; set; }

	int Score { get; set; }

	bool IsFirstPass { get; set; }
}
