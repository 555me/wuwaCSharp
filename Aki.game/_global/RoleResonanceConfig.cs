using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RoleResonanceConfig : ConfigBase
{
	private static RoleResonanceConfig? _Instance;

	public static RoleResonanceConfig Instance => _Instance;

	public List<ResonantChain>? GetRoleResonanceList(int groupId)
	{
		List<ResonantChain> list = ConfigCommon.ToList<ResonantChain>(ConfigResonantChainByGroupId.GetConfigList(groupId, true));
		if (list == null)
		{
			return null;
		}
		list.Sort((ResonantChain a, ResonantChain b) => a.GroupIndex - b.GroupIndex);
		return list;
	}

	public Nullable GetRoleResonanceById(int resonanceId)
	{
		return ConfigResonantChainById.GetConfig(resonanceId, true);
	}

	public int GetResonanceMaxLevel()
	{
		return ConfigCommonParamById.GetIntConfig("ResonantChainMaxLevel").Value;
	}

	public static RoleResonanceConfig GetOrCreateInstance()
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
		_Instance = new RoleResonanceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleResonanceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
