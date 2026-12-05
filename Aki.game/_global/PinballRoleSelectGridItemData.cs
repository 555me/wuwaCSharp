using System.Collections.Generic;

public class PinballRoleSelectGridItemData : IPinballRoleSelectGridItemData
{
	public PinballRoleDataBase RoleData { get; set; }

	public IPinballItemDataRole ItemData { get; set; }

	public List<int> ClassIdList { get; set; }

	public bool IsSelected { get; set; }

	public int FormationIndex { get; set; }
}
