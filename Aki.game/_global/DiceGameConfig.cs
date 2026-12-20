using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

[Config(0)]
public class DiceGameConfig : ConfigBase
{
	private static DiceGameConfig? _Instance;

	public static DiceGameConfig Instance => _Instance;

	public Nullable GetActivity(int id)
	{
		return ConfigDiceGameActivityById.GetConfig(id, true);
	}

	public Nullable GetDice(int id)
	{
		if (!IsDiceId(id))
		{
			return null;
		}
		return ConfigDiceGameDiceById.GetConfig(id, true);
	}

	public Nullable GetBadge(int id)
	{
		if (!IsBadgeId(id))
		{
			return null;
		}
		return ConfigDiceGameBadgeById.GetConfig(id, true);
	}

	public Nullable GetCoreBadge(int id)
	{
		if (!IsCoreBadgeId(id))
		{
			return null;
		}
		return ConfigDiceGameCoreBadgeById.GetConfig(id, true);
	}

	internal static bool IsDiceId(int id)
	{
		return InRange(id, InventoryDefine.DiceGameDiceItemRange);
	}

	internal static bool IsBadgeId(int id)
	{
		return InRange(id, InventoryDefine.DiceGameBadgeItemRange);
	}

	internal static bool IsCoreBadgeId(int id)
	{
		return InRange(id, InventoryDefine.DiceGameCoreBadgeItemRange);
	}

	private static bool InRange(int id, int[] range)
	{
		if (id >= range[0])
		{
			return id <= range[1];
		}
		return false;
	}

	public Nullable GetNpc(int id)
	{
		return ConfigDiceGameNpcById.GetConfig(id, true);
	}

	public Nullable GetNpcList(int id)
	{
		return ConfigDiceGameNpcListById.GetConfig(id, true);
	}

	public Nullable GetDungeon(int id)
	{
		return ConfigDiceGameDungeonById.GetConfig(id, true);
	}

	public Nullable GetDungeonGroup(int id)
	{
		return ConfigDiceGameDungeonGroupById.GetConfig(id, true);
	}

	public Nullable GetWeather(int id)
	{
		if (id <= 0)
		{
			return null;
		}
		return ConfigDiceGameWeatherById.GetConfig(id, true);
	}

	public Nullable GetRarity(int id)
	{
		return ConfigDiceGameRarityById.GetConfig(id, true);
	}

	public Nullable GetSuit(int id)
	{
		return ConfigDiceGameSuitById.GetConfig(id, true);
	}

	public Nullable GetEffect(int id)
	{
		return ConfigDiceGameEffectById.GetConfig(id, true);
	}

	public Nullable GetDiceSort(int id)
	{
		return ConfigDiceGameDiceSortById.GetConfig(id, true);
	}

	public Nullable GetTrialTask(int id)
	{
		return ConfigDiceGameTrialTaskById.GetConfig(id, true);
	}

	public Nullable GetPreset(int id)
	{
		return ConfigDiceGamePresetById.GetConfig(id, true);
	}

	public Nullable GetGallery(int categoryId)
	{
		return ConfigDiceGameGalleryByCategoryId.GetConfig(categoryId, true);
	}

	public IReadOnlyList<DiceGameDice> GetAllDice()
	{
		return ConfigDiceGameDiceAll.GetConfigList(true) ?? Array.Empty<DiceGameDice>();
	}

	public IReadOnlyList<DiceGameNpc> GetAllNpcs()
	{
		return ConfigDiceGameNpcAll.GetConfigList(true) ?? Array.Empty<DiceGameNpc>();
	}

	public IReadOnlyList<DiceGameNpcParam> GetNpcParams()
	{
		return ConfigDiceGameNpcParamAll.GetConfigList(true) ?? Array.Empty<DiceGameNpcParam>();
	}

	public IReadOnlyList<DiceGameDungeonGroup> GetDungeonGroups()
	{
		return ConfigDiceGameDungeonGroupAll.GetConfigList(true) ?? Array.Empty<DiceGameDungeonGroup>();
	}

	public IReadOnlyList<DiceGameBadge> GetAllBadges()
	{
		return ConfigDiceGameBadgeAll.GetConfigList(true) ?? Array.Empty<DiceGameBadge>();
	}

	public IReadOnlyList<DiceGameCoreBadge> GetCoreBadges(int activityId)
	{
		return ConfigDiceGameCoreBadgeByActivityId.GetConfigList(activityId, true) ?? Array.Empty<DiceGameCoreBadge>();
	}

	public IReadOnlyList<DiceGameCoreBadgeLevel> GetCoreBadgeLevels(int coreBadgeId)
	{
		return ConfigDiceGameCoreBadgeLevelByCoreBadgeId.GetConfigList(coreBadgeId, true) ?? Array.Empty<DiceGameCoreBadgeLevel>();
	}

	public IReadOnlyList<DiceGameWeather> GetWeathers(int activityId)
	{
		return ConfigDiceGameWeatherByActivityId.GetConfigList(activityId, true) ?? Array.Empty<DiceGameWeather>();
	}

	public IReadOnlyList<DiceGameNpc> GetNpcs(int activityId)
	{
		return ConfigDiceGameNpcByActivityId.GetConfigList(activityId, true) ?? Array.Empty<DiceGameNpc>();
	}

	public IReadOnlyList<DiceGameRank> GetRanks(int activityId)
	{
		return ConfigDiceGameRankByActivityId.GetConfigList(activityId, true) ?? Array.Empty<DiceGameRank>();
	}

	public IReadOnlyList<DiceGamePreset> GetPresets(int activityId)
	{
		return ConfigDiceGamePresetByActivityId.GetConfigList(activityId, true) ?? Array.Empty<DiceGamePreset>();
	}

	public int GetPlayerRankLevel(int activityId, int rankLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = FindPlayerRank(GetRanks(activityId), activityId, rankLevel);
		if (!val.HasValue)
		{
			return 0;
		}
		DiceGameRank valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.RankLevel;
	}

	public Nullable FindPlayerRank(IReadOnlyList<DiceGameRank> ranks, int activityId, int rankLevel)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = null;
		foreach (DiceGameRank rank in ranks)
		{
			DiceGameRank current = rank;
			if (current.ActivityId != activityId || !current.Obtainable || current.RankLevel <= 0 || current.RankLevel > rankLevel)
			{
				continue;
			}
			if (result.HasValue)
			{
				int rankLevel2 = current.RankLevel;
				DiceGameRank value = result.Value;
				if (rankLevel2 <= value.RankLevel)
				{
					continue;
				}
			}
			result = current;
		}
		return result;
	}

	public int GetContinueRemainingMinimum(int weatherId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (weatherId == 40106)
		{
			Nullable weather = GetWeather(weatherId);
			if (weather.HasValue)
			{
				DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
				if (valueOrDefault.ProperValLength != 0)
				{
					if (!int.TryParse(valueOrDefault.ProperVal(0), out var result))
					{
						return 0;
					}
					return Math.Max(0, result);
				}
			}
		}
		return 0;
	}

	public bool TryGetBountyPresentation(DiceGameEntityDataComponent core, out int maximum, out int damage, out int triggered)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		maximum = (damage = (triggered = 0));
		DiceGameMatchEffect val = NoLinq.FirstOrDefault<DiceGameMatchEffect>((IEnumerable<DiceGameMatchEffect>)core.Effects, (Func<DiceGameMatchEffect, bool>)((DiceGameMatchEffect value) =>
		{
			int confId = value.ConfId;
			return (uint)(confId - 10006) <= 2u;
		}));
		if (val == null)
		{
			return false;
		}
		foreach (DiceGameCoreBadgeLevel coreBadgeLevel in GetCoreBadgeLevels(core.ConfId))
		{
			DiceGameCoreBadgeLevel current = coreBadgeLevel;
			if (current.Level == core.GetBadgeLevel() && current.ProperValLength >= 3)
			{
				if (!int.TryParse(current.ProperVal(2), out maximum) || !int.TryParse(current.ProperVal(1), out damage))
				{
					return false;
				}
				triggered = val.TriggeredCount;
				int num = maximum;
				return num > 0 && num <= 12 && damage >= 0;
			}
		}
		return false;
	}

	public int GetItemQualityId(int rarity)
	{
		if (rarity < 1 || rarity > 6)
		{
			return 0;
		}
		return rarity;
	}

	public bool TryResolveFacePoint(int incId, int faceIndex, IReadOnlyDictionary<int, DiceGameEntityDataComponent> entities, out int point)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		point = faceIndex + 1;
		if (faceIndex < 0 || faceIndex > 5)
		{
			return false;
		}
		if (GlobalData.GameInstance != null && entities.TryGetValue(incId, out DiceGameEntityDataComponent value))
		{
			Nullable dice = GetDice(value.ConfId);
			if (dice.HasValue)
			{
				DiceGameDice valueOrDefault = dice.GetValueOrDefault();
				if (faceIndex < valueOrDefault.FacePointLength)
				{
					point = valueOrDefault.FacePoint(faceIndex);
				}
			}
		}
		int num = point;
		if (num >= 1)
		{
			return num <= 6;
		}
		return false;
	}

	public static DiceGameConfig GetOrCreateInstance()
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
		_Instance = new DiceGameConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGameConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
