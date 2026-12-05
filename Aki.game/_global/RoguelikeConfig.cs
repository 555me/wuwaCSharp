using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RoguelikeConfig : ConfigBase
{
	private static RoguelikeConfig? _Instance;

	public static RoguelikeConfig Instance => _Instance;

	public Nullable GetRogueBuffConfig(int id)
	{
		return ConfigRogueBuffPoolById.GetConfig(id, true);
	}

	public Nullable GetRogueCharacterConfig(int id)
	{
		return ConfigRogueCharacterById.GetConfig(id, true);
	}

	public Nullable GetRoguePhantomConfig(int id)
	{
		if (id == 0)
		{
			return null;
		}
		return ConfigRoguePokemonById.GetConfig(id, true);
	}

	public Nullable GetRogueAffixConfig(int id)
	{
		return ConfigRogueAffixById.GetConfig(id, true);
	}

	public Nullable GetRogueCharacterBuffConfig(int id)
	{
		return ConfigRogueCharacterBuffById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueTalentTree>? GetRogueTalentTreeConfig()
	{
		return ConfigRogueTalentTreeAll.GetConfigList(true) ?? Array.Empty<RogueTalentTree>();
	}

	public Nullable GetRogueTalentTreeById(int id)
	{
		return ConfigRogueTalentTreeById.GetConfig(id, true);
	}

	public Nullable GetRogueTalentTreeDescConfig(int id)
	{
		return ConfigRogueTalentTreeDescById.GetConfig(id, true);
	}

	public Nullable GetRogueParamConfig(int id = 1)
	{
		return ConfigRogueParamById.GetConfig(id, true);
	}

	public Nullable GetRogueCurrencyConfig(int id)
	{
		return ConfigRogueCurrencyById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueSeasonReward>? GetRogueSeasonReward(int seasonId)
	{
		return ConfigRogueSeasonRewardBySeasonId.GetConfigList(seasonId, true);
	}

	public IReadOnlyList<RogueToken>? GetRogueTokenBySeasonId(int seasonId = 0)
	{
		return ConfigRogueTokenBySeasonId.GetConfigList(seasonId, true);
	}

	public Nullable GetRogueSeasonConfigById(int id)
	{
		return ConfigRogueSeasonById.GetConfig(id, true);
	}

	public IReadOnlyList<RogueSeason>? GetRogueSeasonConfigList()
	{
		return ConfigRogueSeasonAll.GetConfigList(true);
	}

	public Nullable GetRogueEventConfigById(int id)
	{
		return ConfigRogueEventById.GetConfig(id, true);
	}

	public Nullable GetRogueQualityConfigByQualityId(int id)
	{
		return ConfigRogueQualityConfigById.GetConfig(id, true);
	}

	public Nullable GetElementLevelConfigById(int level)
	{
		return ConfigElementLevelByLevel.GetConfig(level, true);
	}

	public Nullable GetRoguelikeRoomTypeConfigById(int id)
	{
		return ConfigRogueRoomTypeById.GetConfig(id, true);
	}

	public Nullable GetRoguelikePopularEntriesById(int id)
	{
		return ConfigRougePopularEntrieById.GetConfig(id, true);
	}

	public IReadOnlyList<RougePopularEntrie>? GetRoguelikePopularEntries()
	{
		return ConfigRougePopularEntrieAll.GetConfigList(true);
	}

	public Nullable GetRoguelikeSpecialConfig(int id)
	{
		return ConfigRougeMiraclecreationById.GetConfig(id, true);
	}

	public Nullable GetRoguelikeMiraclecreationColorConfig(int id)
	{
		return ConfigRougeMiraclecreationColorById.GetConfig(id, true);
	}

	public Nullable GetRoguePopularEntrieArg(int seasonId, int instanceId)
	{
		return ConfigRoguePopularEntrieArgBySeasonIdAndInstId.GetConfig(seasonId, instanceId, true);
	}

	public Nullable GetRogueRoomShowConfig(int roomId)
	{
		return ConfigRogueRoomShowConfigById.GetConfig(roomId, true);
	}

	public Nullable GetRoguelikeRoomPoolConfig(int id)
	{
		return ConfigRogueRoomPoolById.GetConfig(id, true);
	}

	public Nullable GetRogueInstConfig(int instanceId)
	{
		return ConfigRogueInstByInstId.GetConfig(instanceId, true);
	}

	public Nullable GetRogueHotEntryGroupConfig(int groupId)
	{
		return ConfigRogueHotEntryGroupByGroupId.GetConfig(groupId, true);
	}

	public Nullable GetRogueHotEntryConfig(int id)
	{
		return ConfigRogueHotEntryById.GetConfig(id, true);
	}

	public Nullable GetRogueHotEntryOverviewConfig(int id)
	{
		return ConfigRogueHotEntryOverviewById.GetConfig(id, true);
	}

	public Nullable GetRogueHotEntryTypeConfig(int id)
	{
		return ConfigRogueHotEntryTypeById.GetConfig(id, true);
	}

	public Nullable GetRogueSkillConfig(int id)
	{
		return ConfigRogueSkillById.GetConfig(id, true);
	}

	public Nullable GetRogueTowerConfig(int id)
	{
		return ConfigRogueTowerById.GetConfig(id, true);
	}

	public Nullable GetRogueTowerBuffConfig(int id)
	{
		return ConfigRogueTowerBuffById.GetConfig(id, true);
	}

	public static RoguelikeConfig GetOrCreateInstance()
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
		_Instance = new RoguelikeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoguelikeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
