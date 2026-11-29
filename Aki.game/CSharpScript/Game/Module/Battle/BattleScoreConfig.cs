using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Battle;

public class BattleScoreConfig : ConfigBase
{
	private static BattleScoreConfig? _Instance;

	public static BattleScoreConfig Instance => _Instance;

	public Nullable GetBattleScoreConfig(int id)
	{
		return ConfigBattleScoreConfById.GetConfig(id, true);
	}

	public Nullable GetBattleScoreLevelConfig(int id)
	{
		return ConfigBattleScoreLevelConfById.GetConfig(id, true);
	}

	public IReadOnlyList<BattleScoreLevelConf>? GetBattleScoreActionConfigByGroupId(int groupId)
	{
		return ConfigBattleScoreLevelConfByGroupId.GetConfigList(groupId, true);
	}

	public static BattleScoreConfig GetOrCreateInstance()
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
		_Instance = new BattleScoreConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleScoreConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
