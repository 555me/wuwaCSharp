using System.Collections.Generic;

public class BabelTowerLevelInfo : IBabelTowerLevelInfo
{
	public int BabelTowerLevelId { get; set; }

	public int InstanceId { get; set; }

	public List<int> RoleList { get; set; }

	public List<int> BuffList { get; set; }

	public int BuffCount { get; set; }

	public int StarNumber { get; set; }
}
