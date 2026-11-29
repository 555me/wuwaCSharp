using System.Collections.Generic;

public interface IPinballRoleSelectGridItemData
{
	PinballRoleDataBase RoleData { get; set; }

	IPinballItemDataRole ItemData { get; set; }

	List<int> ClassIdList { get; set; }

	bool IsSelected { get; set; }

	int FormationIndex { get; set; }
}
