using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Battle;

[Config(0)]
public class MoraleBattleConfig : ConfigBase
{
	private static MoraleBattleConfig? _Instance;

	public static MoraleBattleConfig Instance => _Instance;

	public Nullable GetMoraleConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigMoralePlayById.GetConfig(id, true);
	}

	public Nullable GetExpConfig(int id)
	{
		return ConfigMoraleKeepLevelById.GetConfig(id, true);
	}

	public IReadOnlyList<MoraleKeepLevel>? GetAllExpConfig()
	{
		return ConfigMoraleKeepLevelAll.GetConfigList(true);
	}

	public Nullable GetLevelDiffConfig(int id)
	{
		return ConfigMoraleLevelDiffById.GetConfig(id, true);
	}

	public Nullable GetLevelDiffShowConfig(int id)
	{
		return ConfigMoraleLevelDiffShowById.GetConfig(id, true);
	}

	public IReadOnlyList<MoraleLevelDiffShow>? GetAllLevelDiffShowConfig()
	{
		return ConfigMoraleLevelDiffShowAll.GetConfigList(true);
	}

	public static MoraleBattleConfig GetOrCreateInstance()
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
		_Instance = new MoraleBattleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleBattleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
