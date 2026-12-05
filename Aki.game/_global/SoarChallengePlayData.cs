using System;
using System.Collections.Generic;

public class SoarChallengePlayData
{
	public int TabIndex { get; set; }

	public int PlayId { get; set; }

	public int JumpId { get; set; }

	public string NameTextId { get; set; } = "";

	public List<int> RewardIds { get; } = new List<int>();

	public bool IsUnlock { get; set; }

	public bool IsNew { get; set; }

	public int HighestPoint { get; set; }

	public Func<List<int>, bool> CheckRedDot { get; set; }

	public Func<List<int>, bool> CheckFinished { get; set; }

	public bool HasRedDot => CheckRedDot(RewardIds);

	public bool IsFinished => CheckFinished(RewardIds);
}
