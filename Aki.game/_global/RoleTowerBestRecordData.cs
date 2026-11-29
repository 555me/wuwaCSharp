using System.Collections.Generic;

public class RoleTowerBestRecordData
{
	public int LevelId;

	public int MainRoleId;

	public bool IsAllPassed;

	public List<RoleTowerStageRecordData> StageRecords = new List<RoleTowerStageRecordData>();
}
