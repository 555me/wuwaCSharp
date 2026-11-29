using System;
using System.Collections.Generic;

public class PinballSettleResultViewParam : IPinballSettleResultViewParam
{
	public int LevelId { get; set; }

	public EPinballLevelShowType LevelType { get; set; }

	public bool IsWin { get; set; }

	public int MostValuablePlayerRoleId { get; set; }

	public Dictionary<int, float> Roles { get; set; } = new Dictionary<int, float>();

	public bool[] StarInfo { get; set; } = Array.Empty<bool>();

	public int Score { get; set; }

	public bool IsFirstPass { get; set; }
}
