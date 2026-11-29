using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Common;

[Config(0)]
public class AudioConfig : ConfigBase
{
	private List<int>? RoleInfoAudioList;

	private static AudioConfig? _Instance;

	public static AudioConfig Instance => _Instance;

	public Nullable GetAudioPath(string name)
	{
		return ConfigAudioById.GetConfig(name, true);
	}

	public Nullable GetMapConfig(int mapId)
	{
		return ConfigMapAudioById.GetConfig(mapId, true);
	}

	public Nullable GetRoleConfig(int roleId)
	{
		return ConfigRoleSkinAudioById.GetConfig(roleId, true);
	}

	public Nullable GetRoleInfoConfig(int roleId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (RoleInfoAudioList == null)
		{
			RoleInfoAudioList = new List<int>();
			IReadOnlyList<RoleInfoAudio> configList = ConfigRoleInfoAudioAll.GetConfigList(true);
			if (configList != null)
			{
				foreach (RoleInfoAudio item in configList)
				{
					RoleInfoAudio current = item;
					RoleInfoAudioList.Add(current.RoleId);
				}
			}
		}
		if (RoleInfoAudioList.Contains(roleId))
		{
			return ConfigRoleInfoAudioByRoleId.GetConfig(roleId, true);
		}
		return null;
	}

	public static AudioConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AudioConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AudioConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
