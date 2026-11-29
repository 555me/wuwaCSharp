using System.Collections.Generic;

public class RoleTowerStageData
{
	public int Id;

	public bool IsPassed;

	public bool IsCurrent;

	public long TimeDeltaSum;

	public long PassRemainTime;

	public List<int> PassTeamRoleIds = new List<int>();

	public List<RoleTowerRoleSnapshotData> RoleSnapshots = new List<RoleTowerRoleSnapshotData>();
}
