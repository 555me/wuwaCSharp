using System;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class AbyssChallengePassRoleInfo
{
	private int RoleSkinId;

	private int RoleLevel;

	private int DangoId;

	private int[] EquipmentList = Array.Empty<int>();

	public int GetRoleSkinId()
	{
		return RoleSkinId;
	}

	public int GetRoleLevel()
	{
		return RoleLevel;
	}

	public int GetDangoId()
	{
		return DangoId;
	}

	public int[] GetEquipmentList()
	{
		return EquipmentList;
	}

	public void Phrase(AbyssPassRoleInfo data)
	{
		RoleSkinId = data.RoleSkinId;
		RoleLevel = data.RoleLevel;
		DangoId = data.LittleRoleId;
		RepeatedField<int> pluginItemIds = data.PluginItemIds;
		int[] array = new int[pluginItemIds.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = pluginItemIds[i];
		}
		EquipmentList = array;
	}
}
