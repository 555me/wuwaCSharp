using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FloroRanchConfig : ConfigBase
{
	private static FloroRanchConfig? _Instance;

	public static FloroRanchConfig Instance => _Instance;

	public Nullable GetFloroRanchActivityConfig(int activityId)
	{
		Nullable config = ConfigFloroRanchActivityById.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchActivity表无效id", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchIns> GetFloroRanchDungeonConfigList(int activityId)
	{
		IReadOnlyList<FloroRanchIns> configList = ConfigFloroRanchInsByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchIns表 无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<FloroRanchIns>();
		}
		return configList;
	}

	public Nullable GetFloroRanchSubDungeonConfig(int id)
	{
		Nullable config = ConfigFloroRanchSubInsById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchSubIns表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchRarity> GetFloroRanchRarityConfigList()
	{
		IReadOnlyList<FloroRanchRarity> configList = ConfigFloroRanchRarityAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchRarity表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchRarity>();
		}
		return configList;
	}

	public Nullable GetFloroRanchRaceConfig(int id)
	{
		Nullable config = ConfigFloroRanchRaceById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchRace表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchRace> GetFloroRanchRaceConfigList()
	{
		IReadOnlyList<FloroRanchRace> configList = ConfigFloroRanchRaceAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchRace表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchRace>();
		}
		return configList;
	}

	public Nullable GetFloroRanchCardConfig(int id)
	{
		Nullable config = ConfigFloroRanchCardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchCard表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchCard> GetFloroRanchCardConfigList()
	{
		IReadOnlyList<FloroRanchCard> configList = ConfigFloroRanchCardAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchCard表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchCard>();
		}
		return configList;
	}

	public Nullable GetFloroRanchToyConfig(int id)
	{
		Nullable config = ConfigFloroRanchToyById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchToy表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchToy> GetFloroRanchToyConfigList()
	{
		IReadOnlyList<FloroRanchToy> configList = ConfigFloroRanchToyAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchToy表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchToy>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchTerrain> GetFloroRanchTerrainConfigList()
	{
		IReadOnlyList<FloroRanchTerrain> configList = ConfigFloroRanchTerrainAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchTerrain表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchTerrain>();
		}
		return configList;
	}

	public Nullable GetFloroRanchSkillConfig(int id)
	{
		Nullable config = ConfigFloroRanchSkillById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchSkill表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchSkill> GetFloroRanchSkillConfigList()
	{
		IReadOnlyList<FloroRanchSkill> configList = ConfigFloroRanchSkillAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchSkill表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchSkill>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchTech> GetFloroRanchTechnologyConfigList(int activityId)
	{
		IReadOnlyList<FloroRanchTech> configList = ConfigFloroRanchTechByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchTech表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<FloroRanchTech>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchTask> GetFloroRanchTaskConfigList(int activityId)
	{
		IReadOnlyList<FloroRanchTask> configList = ConfigFloroRanchTaskByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchTask表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<FloroRanchTask>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchReward> GetFloroRanchRewardConfigList(int activityId)
	{
		IReadOnlyList<FloroRanchReward> configList = ConfigFloroRanchRewardByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchReward表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<FloroRanchReward>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchFilterType> GetFloroRanchFilterTypeConfigList()
	{
		IReadOnlyList<FloroRanchFilterType> configList = ConfigFloroRanchFilterTypeAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchFilterType表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchFilterType>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchCardGroup> GetFloroRanchCardGroupConfigList()
	{
		IReadOnlyList<FloroRanchCardGroup> configList = ConfigFloroRanchCardGroupAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchCardGroup表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchCardGroup>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchCurrency> GetFloroRanchCurrencyConfigList()
	{
		IReadOnlyList<FloroRanchCurrency> configList = ConfigFloroRanchCurrencyAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchCurrency表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchCurrency>();
		}
		return configList;
	}

	public Nullable GetFloroRanchBuffById(int id)
	{
		Nullable config = ConfigFloroRanchBuffById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchBuff表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetFloroRanchWeeklyEventById(int id)
	{
		Nullable config = ConfigFloroRanchWeeklyEventById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchWeeklyEvent表获取失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetFloroRanchWeeklyChoiceById(int id)
	{
		Nullable config = ConfigFloroRanchWeeklyChoiceById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)79, "FloroRanchWeeklyChoice表获取失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<FloroRanchAudio> GetFloroRanchAudioConfigList()
	{
		IReadOnlyList<FloroRanchAudio> configList = ConfigFloroRanchAudioAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchAudio表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchAudio>();
		}
		return configList;
	}

	public IReadOnlyList<FloroRanchTaskTab> GetFloroRanchTaskTabConfigList()
	{
		IReadOnlyList<FloroRanchTaskTab> configList = ConfigFloroRanchTaskTabAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)72, "FloroRanchTaskTab表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<FloroRanchTaskTab>();
		}
		return configList;
	}

	public Nullable GetFloroRanchTagConfig(int tagId)
	{
		Nullable config = ConfigFloroRanchTagById.GetConfig(tagId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchTag表无效tagId", new ReadOnlySpan<(string, object)>(("tagId", (object)tagId)));
			return null;
		}
		return config;
	}

	public Nullable GetFloroRanchActionConfig(int actionId)
	{
		Nullable config = ConfigFloroRanchActionById.GetConfig(actionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)59, "FloroRanchAction表无效actionId", new ReadOnlySpan<(string, object)>(("actionId", (object)actionId)));
			return null;
		}
		return config;
	}

	public static FloroRanchConfig GetOrCreateInstance()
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
		_Instance = new FloroRanchConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FloroRanchConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
