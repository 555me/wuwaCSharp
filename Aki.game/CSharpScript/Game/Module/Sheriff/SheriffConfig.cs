using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Sheriff;

[Config(0)]
public class SheriffConfig : ConfigBase
{
	private static SheriffConfig? _Instance;

	public static SheriffConfig Instance => _Instance;

	public Nullable GetAnomalyConfigById(int id)
	{
		Nullable config = ConfigSheriffAnomalyById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffAnomaly数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetClueConfigById(int id)
	{
		Nullable config = ConfigSheriffClueById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffClue数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetAnomalyConfigByQuestionId(int questionId)
	{
		Nullable config = ConfigSheriffAnomalyByQuestionId.GetConfig(questionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffAnomaly数据无效", new ReadOnlySpan<(string, object)>(("QuestionId", (object)questionId)));
		}
		return config;
	}

	public IReadOnlyList<SheriffClue> GetAllClueConfig()
	{
		IReadOnlyList<SheriffClue> configList = ConfigSheriffClueAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffClue数据无效", default(ReadOnlySpan<(string, object)>));
		}
		IReadOnlyList<SheriffClue> readOnlyList = configList;
		return readOnlyList ?? new List<SheriffClue>();
	}

	public Nullable GetCriminalConfigById(int id)
	{
		Nullable config = ConfigSheriffCriminalById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffCriminal数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetCriminalConfigByIdentityId(int identityId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SheriffCriminal> configList = ConfigSheriffCriminalByIdentityId.GetConfigList(identityId, true);
		Nullable result = ((configList != null && configList.Count > 0) ? new Nullable(configList[0]) : ((Nullable)null));
		if (!result.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffCriminal数据无效", new ReadOnlySpan<(string, object)>(("IdentityId", (object)identityId)));
		}
		return result;
	}

	public Nullable GetEndingConfigById(int id)
	{
		Nullable config = ConfigSheriffEndingById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffEnding数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetIdentityConfigById(int id)
	{
		Nullable config = ConfigSheriffIdentityById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffIdentity数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetProgressConfigById(int id)
	{
		Nullable config = ConfigSheriffProgressById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffProgress数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetZoneConfigById(int id)
	{
		Nullable config = ConfigSheriffZoneById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffZone数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SheriffZone> GetZoneConfigAll()
	{
		IReadOnlyList<SheriffZone> configList = ConfigSheriffZoneAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffZone数据无效", default(ReadOnlySpan<(string, object)>));
		}
		IReadOnlyList<SheriffZone> readOnlyList = configList;
		return readOnlyList ?? new List<SheriffZone>();
	}

	public Nullable GetQuestionMainById(int id)
	{
		Nullable config = ConfigSheriffQuestionMainCsvById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffQuestionMain数据无效", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetQuestionById(int id)
	{
		Nullable config = ConfigSheriffQuestionCsvById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)78, "SheriffQuestion数据无效", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetMapConfigById(int id)
	{
		Nullable config = ConfigSheriffMapById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffMap数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public Nullable GetAnomalyConfigByMarkId(int markId)
	{
		Nullable config = ConfigSheriffAnomalyByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffAnomaly数据无效", default(ReadOnlySpan<(string, object)>));
		}
		return config;
	}

	public Nullable GetQuestConfigByMarkId(int markId)
	{
		Nullable config = ConfigSheriffQuestByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffQuest数据无效", default(ReadOnlySpan<(string, object)>));
		}
		return config;
	}

	public Nullable GetQuestConfigByQuestId(int questId)
	{
		Nullable config = ConfigSheriffQuestByQuestId.GetConfig(questId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffQuest数据无效", default(ReadOnlySpan<(string, object)>));
		}
		return config;
	}

	public IReadOnlyList<SheriffQuest>? GetQuestConfigByZoneId(int zoneId)
	{
		IReadOnlyList<SheriffQuest> configList = ConfigSheriffQuestByZoneId.GetConfigList(zoneId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffQuest数据无效", new ReadOnlySpan<(string, object)>(("ZoneId", (object)zoneId)));
		}
		return configList;
	}

	public Nullable GetAnomalyConfigByCriminalId(int criminalId)
	{
		Nullable config = ConfigSheriffAnomalyByCriminalId.GetConfig(criminalId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffAnomaly数据无效", default(ReadOnlySpan<(string, object)>));
		}
		return config;
	}

	public IReadOnlyList<SheriffProgress> GetProgressConfigListByAnomalyId(int anomalyId)
	{
		IReadOnlyList<SheriffProgress> configList = ConfigSheriffProgressBySheriffAnomalyId.GetConfigList(anomalyId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)347, (ELogAuthor)88, "SheriffProgress数据无效", new ReadOnlySpan<(string, object)>(("Id", (object)anomalyId)));
		}
		IReadOnlyList<SheriffProgress> readOnlyList = configList;
		return readOnlyList ?? new List<SheriffProgress>();
	}

	public static SheriffConfig GetOrCreateInstance()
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
		_Instance = new SheriffConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SheriffConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
