using System.Collections.Generic;

public interface IBabelTowerLevelInfo
{
	int BabelTowerLevelId { get; set; }

	int InstanceId { get; set; }

	List<int> RoleList { get; set; }

	List<int> BuffList { get; set; }

	int BuffCount { get; set; }

	int StarNumber { get; set; }
}
