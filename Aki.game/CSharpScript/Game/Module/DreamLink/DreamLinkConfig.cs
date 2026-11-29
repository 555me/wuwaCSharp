using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkConfig : ConfigBase
{
	private static DreamLinkConfig? _Instance;

	public static DreamLinkConfig Instance => _Instance;

	public Nullable GetDreamLinkRoleDungeonConfig(int id)
	{
		return ConfigDreamLinkRoleDungeonById.GetConfig(id, true);
	}

	public Nullable GetActivityConfig(int id)
	{
		return ConfigRogueWhiteCatById.GetConfig(id, true);
	}

	public Nullable GetRogueBossInstanceConfig(int id)
	{
		return ConfigRogueBossInstanceById.GetConfig(id, true);
	}

	public Nullable GetRoleConfig(int id)
	{
		return ConfigBattleLinkCharacterById.GetConfig(id, true);
	}

	public IReadOnlyList<BattleLinkCharacter>? GetRoleConfigList()
	{
		return ConfigBattleLinkCharacterAll.GetConfigList(true);
	}

	public Nullable GetEnergyRewardConfig(int id)
	{
		return ConfigRogueWhiteCatRewardById.GetConfig(id, true);
	}

	public Nullable GetWorldRunConfig(int id)
	{
		return ConfigDreamLinkWorldRunById.GetConfig(id, true);
	}

	public Nullable GetWorldRunConfigByMarkId(int markId)
	{
		return ConfigDreamLinkWorldRunByMarkId.GetConfig(markId, true);
	}

	public Nullable GetLimitTimeRewardConfig(int id)
	{
		return ConfigRogueLimitTimeRewardById.GetConfig(id, true);
	}

	public Nullable GetBossRewardConfig(int id)
	{
		return ConfigRogueWhiteCatBossRewardById.GetConfig(id, true);
	}

	public static DreamLinkConfig GetOrCreateInstance()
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
		_Instance = new DreamLinkConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DreamLinkConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
