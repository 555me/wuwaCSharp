using System.Collections.Generic;

public class ILimitContext
{
	public int DungeonId;

	public IReadOnlyList<int> CurrentRoleIds = new List<int>();

	public int CandidateRoleId;
}
