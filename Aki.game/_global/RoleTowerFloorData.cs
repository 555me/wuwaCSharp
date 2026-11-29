using System.Collections.Generic;

public class RoleTowerFloorData
{
	public int Id;

	public bool IsPassed;

	public bool IsCurrent;

	public long TimeDeltaSum;

	public long PassRemainTime;

	public List<int> PassTeamRoleIds = new List<int>();
}
