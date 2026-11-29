using System;
using System.Collections.Generic;

public class DangoAbyssRankRoleData
{
	public bool IsEmpty = true;

	public int RoleSkinId;

	public int RoleLevel;

	public int DangoId;

	public bool IsOnline;

	public int Pos;

	public int[] DangoEquipIds = Array.Empty<int>();

	public Dictionary<int, int> GetEquipPluginMap()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < 9; i++)
		{
			dictionary[i] = 0;
		}
		for (int j = 0; j < DangoEquipIds.Length; j++)
		{
			dictionary[j] = DangoEquipIds[j];
		}
		return dictionary;
	}
}
