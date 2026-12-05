using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

[Config(0)]
public class ActivityMatchThreeConfig : ConfigBase
{
	private static ActivityMatchThreeConfig? _Instance;

	public static ActivityMatchThreeConfig Instance => _Instance;

	public Nullable GetLevelConfig(int levelId)
	{
		if (levelId <= 0)
		{
			return null;
		}
		Nullable config = ConfigMatchThreeLevelById.GetConfig(levelId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "三消找不到对应关卡配置", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
		}
		return config;
	}

	public Nullable GetGoalConfig(int goalId)
	{
		if (goalId <= 0)
		{
			return null;
		}
		return ConfigMatchThreeGoalById.GetConfig(goalId, true);
	}

	public string BuildLevelDetailTitle(MatchThreeLevel levelConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string text = ResolveLevelTitle(levelConfig);
		if (levelConfig.EndLess)
		{
			return text;
		}
		string text2 = ConfigMultiTextLang.GetLocalTextNew((levelConfig.Difficulty == 0) ? "Tetristext_06" : "Tetristext_07", (string)null) ?? string.Empty;
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		if (string.IsNullOrEmpty(text))
		{
			return text2;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MatchThree_LevelDetailTitle", (string)null) ?? string.Empty, new string[2] { text, text2 });
	}

	public int GetReportDifficulty(int levelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		if (!levelConfig.HasValue)
		{
			return 1;
		}
		MatchThreeLevel value = levelConfig.Value;
		if (value.EndLess)
		{
			return 3;
		}
		value = levelConfig.Value;
		if (value.Difficulty != 0)
		{
			return 2;
		}
		return 1;
	}

	public string ResolveLevelTitle(MatchThreeLevel levelConfig)
	{
		if (!string.IsNullOrEmpty(levelConfig.Title))
		{
			return ResolveDisplayText(levelConfig.Title);
		}
		return string.Empty;
	}

	public string? GetLevelTitleTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		object obj;
		if (!levelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public string? GetLevelEnvironmentDescTextId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = GetGameplayConfig(levelId);
		object obj;
		if (!gameplayConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MatchThreeGameplay valueOrDefault = gameplayConfig.GetValueOrDefault();
			obj = valueOrDefault.EnvironmentDesc;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public bool HasLevelEnvironments(int levelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = GetGameplayConfig(levelId);
		if (gameplayConfig.HasValue)
		{
			MatchThreeGameplay value = gameplayConfig.Value;
			return value.EnviromentsLength > 0;
		}
		return false;
	}

	public string GetGoalPieceDisplayName(MatchThreeGoal goal)
	{
		string text = (EGoalCondType)goal.CondType switch
		{
			EGoalCondType.ClearCharger => "PieceName_2003", 
			EGoalCondType.ClearHourglass => "PieceName_2004", 
			_ => null, 
		};
		if (text == null)
		{
			return string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? string.Empty;
	}

	public Nullable GetRoleConfig(int roleId)
	{
		if (roleId <= 0)
		{
			return null;
		}
		Nullable config = ConfigMatchThreeRoleById.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "三消找不到对应角色配置", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		return config;
	}

	public Nullable GetSkillConfig(int skillId)
	{
		if (skillId <= 0)
		{
			return null;
		}
		Nullable config = ConfigMatchThreeSkillById.GetConfig(skillId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "三消找不到对应技能配置", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
		}
		return config;
	}

	public IReadOnlyList<MatchThreeRole> GetAllRoleConfigs()
	{
		IReadOnlyList<MatchThreeRole> configList = ConfigMatchThreeRoleAll.GetConfigList(true);
		if (configList == null || configList.Count == 0)
		{
			return Array.Empty<MatchThreeRole>();
		}
		List<MatchThreeRole> list = new List<MatchThreeRole>(configList);
		list.Sort((MatchThreeRole a, MatchThreeRole b) => a.Id.CompareTo(b.Id));
		return list;
	}

	public Nullable GetGameplayConfig(int gameplayId)
	{
		if (gameplayId <= 0)
		{
			return null;
		}
		return ConfigMatchThreeGameplayById.GetConfig(gameplayId, true);
	}

	public Nullable GetEnviromentConfig(int enviromentId)
	{
		if (enviromentId <= 0)
		{
			return null;
		}
		return ConfigMatchThreeEnviromentById.GetConfig(enviromentId, true);
	}

	public Nullable GetTileDefineConfig(int tileId)
	{
		if (tileId <= 0)
		{
			return null;
		}
		return ConfigMatchThreeTileDefineById.GetConfig(tileId, true);
	}

	public MatchThreePopupInfoViewParams BuildPopupInfoParams(int levelId, int roleId = 0, bool includeTiles = true, int focusTileId = 0, int focusEnvId = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		MatchThreePopupInfoViewParams matchThreePopupInfoViewParams = new MatchThreePopupInfoViewParams();
		Nullable gameplayConfig = GetGameplayConfig(levelId);
		if (!gameplayConfig.HasValue)
		{
			return matchThreePopupInfoViewParams;
		}
		if (includeTiles)
		{
			FillPopupTileList(matchThreePopupInfoViewParams, gameplayConfig.Value, roleId);
		}
		FillPopupEnvList(matchThreePopupInfoViewParams, gameplayConfig.Value);
		if (focusTileId > 0)
		{
			matchThreePopupInfoViewParams.FocusTileIndex = matchThreePopupInfoViewParams.TileList.FindIndex((MatchThreeInfoItemData item) => item.Id == focusTileId);
		}
		if (focusEnvId > 0)
		{
			matchThreePopupInfoViewParams.FocusEnvIndex = matchThreePopupInfoViewParams.EnvList.FindIndex((MatchThreeInfoItemData item) => item.Id == focusEnvId);
		}
		return matchThreePopupInfoViewParams;
	}

	private void FillPopupTileList(MatchThreePopupInfoViewParams param, MatchThreeGameplay gameplay, int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		foreach (MatchThreeRole allRoleConfig in GetAllRoleConfigs())
		{
			MatchThreeRole current = allRoleConfig;
			if (current.SpecialTile > 0)
			{
				hashSet.Add(current.SpecialTile);
				if (current.Id == roleId)
				{
					num = current.SpecialTile;
				}
			}
		}
		HashSet<int> added = new HashSet<int>();
		for (int i = 0; i < gameplay.SpecialTilesLength; i++)
		{
			int num2 = gameplay.SpecialTiles(i);
			if (!hashSet.Contains(num2) || num2 == num)
			{
				TryAddPopupTile(param, num2, added);
			}
		}
		if (num > 0)
		{
			TryAddPopupTile(param, num, added);
		}
		List<MatchThreeInfoItemData> list = new List<MatchThreeInfoItemData>(param.TileList);
		list.Sort((MatchThreeInfoItemData a, MatchThreeInfoItemData b) =>
		{
			int num3 = a.SortId.CompareTo(b.SortId);
			return (num3 == 0) ? a.Id.CompareTo(b.Id) : num3;
		});
		param.TileList = list;
	}

	private void TryAddPopupTile(MatchThreePopupInfoViewParams param, int tileId, HashSet<int> added)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (tileId > 0 && added.Add(tileId))
		{
			Nullable tileDefineConfig = GetTileDefineConfig(tileId);
			if (!tileDefineConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "三消特殊棋子定义缺失: MatchThreeTileDefine", new ReadOnlySpan<(string, object)>(("tileId", (object)tileId)));
				return;
			}
			List<MatchThreeInfoItemData> tileList = param.TileList;
			MatchThreeInfoItemData matchThreeInfoItemData = new MatchThreeInfoItemData();
			MatchThreeTileDefine value = tileDefineConfig.Value;
			matchThreeInfoItemData.Id = value.Id;
			value = tileDefineConfig.Value;
			matchThreeInfoItemData.SortId = value.SortId;
			value = tileDefineConfig.Value;
			matchThreeInfoItemData.Name = value.Name ?? string.Empty;
			value = tileDefineConfig.Value;
			matchThreeInfoItemData.Desc = value.Description ?? string.Empty;
			value = tileDefineConfig.Value;
			matchThreeInfoItemData.IconPath = value.TileIconPath ?? string.Empty;
			tileList.Add(matchThreeInfoItemData);
		}
	}

	private void FillPopupEnvList(MatchThreePopupInfoViewParams param, MatchThreeGameplay gameplay)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < gameplay.EnviromentsLength; i++)
		{
			Nullable val = gameplay.Enviroments(i);
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				Nullable enviromentConfig = GetEnviromentConfig(value.Value);
				if (enviromentConfig.HasValue)
				{
					List<MatchThreeInfoItemData> envList = param.EnvList;
					MatchThreeInfoItemData matchThreeInfoItemData = new MatchThreeInfoItemData();
					MatchThreeEnviroment value2 = enviromentConfig.Value;
					matchThreeInfoItemData.Id = value2.Id;
					value2 = enviromentConfig.Value;
					matchThreeInfoItemData.SortId = value2.SortId;
					value2 = enviromentConfig.Value;
					matchThreeInfoItemData.Name = value2.Name ?? string.Empty;
					value2 = enviromentConfig.Value;
					matchThreeInfoItemData.Desc = value2.Description ?? string.Empty;
					value2 = enviromentConfig.Value;
					matchThreeInfoItemData.AddDesc = value2.Comment ?? string.Empty;
					envList.Add(matchThreeInfoItemData);
				}
			}
		}
		List<MatchThreeInfoItemData> list = new List<MatchThreeInfoItemData>(param.EnvList);
		list.Sort((MatchThreeInfoItemData a, MatchThreeInfoItemData b) =>
		{
			int num = a.SortId.CompareTo(b.SortId);
			return (num == 0) ? a.Id.CompareTo(b.Id) : num;
		});
		param.EnvList = list;
	}

	private static string ResolveDisplayText(string? textOrId)
	{
		if (string.IsNullOrEmpty(textOrId))
		{
			return string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew(textOrId, (string)null) ?? textOrId;
	}

	public IReadOnlyList<MatchThreeLevel> GetChapterLevels(MatchThreeChapterSelectData chapterData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<MatchThreeLevel> list = new List<MatchThreeLevel>();
		foreach (int levelId in chapterData.LevelIds)
		{
			Nullable levelConfig = GetLevelConfig(levelId);
			if (levelConfig.HasValue)
			{
				list.Add(levelConfig.Value);
			}
		}
		list.Sort((MatchThreeLevel a, MatchThreeLevel b) =>
		{
			int num = a.Difficulty.CompareTo(b.Difficulty);
			return (num == 0) ? a.Id.CompareTo(b.Id) : num;
		});
		return list;
	}

	public IReadOnlyList<MatchThreeChapterSelectData> GetChapterSelectDataList(IReadOnlyList<int> levelIds)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		if (levelIds.Count == 0)
		{
			return Array.Empty<MatchThreeChapterSelectData>();
		}
		Dictionary<int, List<MatchThreeLevel>> dictionary = new Dictionary<int, List<MatchThreeLevel>>();
		MatchThreeLevel val;
		foreach (int levelId in levelIds)
		{
			Nullable levelConfig = GetLevelConfig(levelId);
			if (!levelConfig.HasValue)
			{
				continue;
			}
			val = levelConfig.GetValueOrDefault();
			if (val.Chapter > 0)
			{
				MatchThreeLevel value = levelConfig.Value;
				if (!dictionary.TryGetValue(value.Chapter, out var value2))
				{
					value2 = new List<MatchThreeLevel>();
					dictionary[value.Chapter] = value2;
				}
				value2.Add(value);
			}
		}
		List<MatchThreeChapterSelectData> list = new List<MatchThreeChapterSelectData>();
		List<KeyValuePair<int, List<MatchThreeLevel>>> list2 = new List<KeyValuePair<int, List<MatchThreeLevel>>>(dictionary);
		list2.Sort((KeyValuePair<int, List<MatchThreeLevel>> a, KeyValuePair<int, List<MatchThreeLevel>> b) => a.Key.CompareTo(b.Key));
		foreach (KeyValuePair<int, List<MatchThreeLevel>> item in list2)
		{
			List<MatchThreeLevel> list3 = new List<MatchThreeLevel>(item.Value);
			list3.Sort((MatchThreeLevel a, MatchThreeLevel b) =>
			{
				int num3 = a.Difficulty.CompareTo(b.Difficulty);
				return (num3 == 0) ? a.Id.CompareTo(b.Id) : num3;
			});
			bool isEndless = false;
			for (int num = 0; num < list3.Count; num++)
			{
				val = list3[num];
				if (val.EndLess)
				{
					isEndless = true;
					break;
				}
			}
			List<int> list4 = new List<int>(list3.Count);
			for (int num2 = 0; num2 < list3.Count; num2++)
			{
				val = list3[num2];
				list4.Add(val.Id);
			}
			list.Add(new MatchThreeChapterSelectData
			{
				Chapter = item.Key,
				IsEndless = isEndless,
				LevelIds = list4
			});
		}
		return list;
	}

	public static ActivityMatchThreeConfig GetOrCreateInstance()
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
		_Instance = new ActivityMatchThreeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMatchThreeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
