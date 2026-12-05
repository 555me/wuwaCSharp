using System.Collections.Generic;

public class RoleTowerStageRecordData
{
	public int StageId;

	public long RemainTimeMs;

	public bool IsPassed;

	public List<int> RoleIds = new List<int>();

	public List<RoleTowerFloorRecordData> FloorRecords = new List<RoleTowerFloorRecordData>();
}
