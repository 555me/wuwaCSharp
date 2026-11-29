using System.Collections.Generic;

public class RoleFlySkinEquipData
{
	public int RoleDataId;

	public Dictionary<EFlySkinType, int> SkinEquipMap = new Dictionary<EFlySkinType, int>();

	public HashSet<int> SkinEquipSet = new HashSet<int>();
}
