using System;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class AbyssFormationRoleSelectDetailInfo
{
	private int RoleId;

	private int DangoId;

	private int[] PluginItemList = Array.Empty<int>();

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetDangoId()
	{
		return DangoId;
	}

	public int[] GetPluginItemList()
	{
		return PluginItemList;
	}

	public void Phrase(AbyssOneRoleSelectInfo data)
	{
		RoleId = data.RoleId;
		DangoId = data.LittleRoleId;
		RepeatedField<int> pluginItemId = data.PluginItemId;
		int[] array = new int[pluginItemId.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = pluginItemId[i];
		}
		PluginItemList = array;
	}
}
