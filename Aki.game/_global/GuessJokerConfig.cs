using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class GuessJokerConfig : ConfigBase
{
	private List<IGuessJokerNpcAndChairInfo> NpcAndChairMatchInfo = new List<IGuessJokerNpcAndChairInfo>();

	private static GuessJokerConfig? _Instance;

	public static GuessJokerConfig Instance => _Instance;

	public Nullable GetJokerLevelById(int levelId)
	{
		Nullable config = ConfigGuessJokerLevelById.GetConfig(levelId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerLevel表无效id", new ReadOnlySpan<(string, object)>(("id", (object)levelId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<GuessJokerLevel> GetJokerLevelList()
	{
		IReadOnlyList<GuessJokerLevel> configList = ConfigGuessJokerLevelAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<GuessJokerLevel>();
		}
		return configList;
	}

	public List<IGuessJokerNpcAndChairInfo> GetNpcAndChairMatchInfo()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (NpcAndChairMatchInfo.Count > 0)
		{
			return NpcAndChairMatchInfo;
		}
		List<IGuessJokerNpcAndChairInfo> list = new List<IGuessJokerNpcAndChairInfo>();
		IReadOnlyList<GuessJokerAiConfig> configList = ConfigGuessJokerAiConfigAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<IGuessJokerNpcAndChairInfo>();
		}
		foreach (GuessJokerAiConfig item in configList)
		{
			GuessJokerAiConfig current = item;
			list.Add(new GuessJokerNpcAndChairInfo
			{
				NpcId = current.NpcId,
				ChairId = current.ChairId
			});
		}
		NpcAndChairMatchInfo = list;
		return NpcAndChairMatchInfo;
	}

	public Nullable GetJokerDeck(int cardId)
	{
		Nullable config = ConfigJokerDeckById.GetConfig(cardId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "JokerDeck表无效id", new ReadOnlySpan<(string, object)>(("id", (object)cardId)));
			return null;
		}
		return config;
	}

	public Nullable GetJokerLevelByNpcId(int npcId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<GuessJokerLevel> configList = ConfigGuessJokerLevelAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (GuessJokerLevel item in configList)
		{
			GuessJokerLevel current = item;
			int aiRole = current.AiRole;
			Nullable jokerAiConfigByRoleId = GetJokerAiConfigByRoleId(aiRole);
			if (jokerAiConfigByRoleId.HasValue)
			{
				GuessJokerAiConfig valueOrDefault = jokerAiConfigByRoleId.GetValueOrDefault();
				if (valueOrDefault.NpcId == npcId)
				{
					return current;
				}
			}
		}
		return null;
	}

	public Nullable GetJokerSkill(int skillId)
	{
		Nullable config = ConfigJokerSkillById.GetConfig(skillId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "JokerSkill表无效id", new ReadOnlySpan<(string, object)>(("id", (object)skillId)));
			return null;
		}
		return config;
	}

	public Nullable GetJokerAiConfigByRoleId(int roleId)
	{
		Nullable config = ConfigGuessJokerAiConfigById.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerAiConfig表无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return config;
	}

	public Nullable GetJokerAiConfigByEntityId(int entityId)
	{
		Nullable config = ConfigGuessJokerAiConfigByNpcId.GetConfig(entityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerAiConfig表无效entityId", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return null;
		}
		return config;
	}

	public Nullable GetJokerAiPlotConfig(EGuessJokerPlayerType playerType, EGuessJokerPlotTiming timing, int extraParam = 0)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int num = ((playerType == EGuessJokerPlayerType.Ai) ? GuessJokerGamePlayModel.Instance.GetRoleId() : 0);
		IReadOnlyList<GuessJokerAIPlotConfig> configList = ConfigGuessJokerAIPlotConfigAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (GuessJokerAIPlotConfig item in configList)
		{
			GuessJokerAIPlotConfig current = item;
			if (current.RoleId == num && current.State == (int)timing && current.ExtraParam == extraParam)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetJokerPlotConfig(int plotId)
	{
		Nullable config = ConfigGuessJokerPlotConfigById.GetConfig(plotId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerPlotConfig表无效id", new ReadOnlySpan<(string, object)>(("id", (object)plotId)));
			return null;
		}
		return config;
	}

	public Nullable GetJokerParam(string key)
	{
		Nullable config = ConfigGuessJokerParamByKey.GetConfig(key, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerParam表无效key", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return null;
		}
		return config;
	}

	public static GuessJokerConfig GetOrCreateInstance()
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
		_Instance = new GuessJokerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuessJokerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
