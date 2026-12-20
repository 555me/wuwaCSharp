using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.RogueBattle;

[Config(0)]
public class RogueBattleConfig : ConfigBase
{
	private static RogueBattleConfig? _Instance;

	public static RogueBattleConfig Instance => _Instance;

	public Nullable GetRogueResBuffPoolById(int id)
	{
		Nullable config = ConfigRogueResBuffPoolById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)78, "RogueBattleTokenItem.RefreshDescText tokenConfig is null", new ReadOnlySpan<(string, object)>(("ConfigId", (object)id)));
		}
		return config;
	}

	public Nullable GetRoomPoolConfig(int id)
	{
		return ConfigRogueResRoomPoolById.GetConfig(id, true);
	}

	public Nullable GetRogueRoomType(int id)
	{
		return ConfigRogueResRoomTypeById.GetConfig(id, true);
	}

	public Nullable GetElementLevelGain(int targetType)
	{
		return ConfigResElementLevelGainByTargetType.GetConfig(targetType, true);
	}

	public Nullable GetRogueResPokemon(int id)
	{
		return ConfigRogueResPokemonById.GetConfig(id, true);
	}

	public Nullable GetRogueResAffix(int id)
	{
		return ConfigRogueResAffixById.GetConfig(id, true);
	}

	public Nullable GetRogueResQualityConfig(int id)
	{
		return ConfigRogueResQualityConfigById.GetConfig(id, true);
	}

	public Nullable GetRogueResBond(int id)
	{
		return ConfigRogueResBondById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueResBond>? GetAllRogueResBond()
	{
		return ConfigRogueResBondAll.GetConfigList(true);
	}

	public Nullable GetRogueResBondRole(int id)
	{
		return ConfigRogueResBondRoleByRoleId.GetConfig(id, true);
	}

	public IReadOnlyList<RogueResBondRole>? GetAllRogueResBondRole()
	{
		return ConfigRogueResBondRoleAll.GetConfigList(true);
	}

	public Nullable GetRogueResCharacterBuff(int id)
	{
		return ConfigRogueResCharacterBuffById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueResSynergyType>? GetAllRogueResBondType()
	{
		return ConfigRogueResSynergyTypeAll.GetConfigList(true);
	}

	public Nullable GetRogueResBondTypeById(int id)
	{
		return ConfigRogueResSynergyTypeById.GetConfig(id, true);
	}

	public Nullable GetRogueResEffectById(int id)
	{
		return ConfigRogueResEffectById.GetConfig(id, true);
	}

	public Nullable GetRogueResEffectTagById(int id)
	{
		return ConfigRogueResEffectTagById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueResTeamLvRule>? GetAllRogueResTeamLvRule()
	{
		return ConfigRogueResTeamLvRuleAll.GetConfigList(true);
	}

	public IReadOnlyList<RogueResSkillLvRule>? GetAllRogueResSkillLvRule()
	{
		return ConfigRogueResSkillLvRuleAll.GetConfigList(true);
	}

	public Nullable GetBondLvConfigByLv(int lv)
	{
		return ConfigRogueResBondLvByLv.GetConfig(lv, true);
	}

	public static RogueBattleConfig GetOrCreateInstance()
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
		_Instance = new RogueBattleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RogueBattleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
