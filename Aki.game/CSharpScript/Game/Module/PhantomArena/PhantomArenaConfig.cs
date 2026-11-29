using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.PhantomArena;

[Config(0)]
public class PhantomArenaConfig : ConfigBase
{
	private static PhantomArenaConfig? _Instance;

	public static PhantomArenaConfig Instance => _Instance;

	public PhantomBattleCard GetPhantomBattleCardConfig(int configId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardById.GetConfig(configId, true).Value;
	}

	public IReadOnlyList<PhantomBattleCard> GetPhantomBattleCardByActivityId(int activityId)
	{
		return ConfigPhantomBattleCardByActivityId.GetConfigList(activityId, true);
	}

	public IReadOnlyList<PhantomBattleCard> GetAllPhantomBattleCard()
	{
		return ConfigPhantomBattleCardAll.GetConfigList(true);
	}

	public PhantomBattleSkill GetPhantomBattleSkillConfig(int skillConfigId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleSkillById.GetConfig(skillConfigId, true).Value;
	}

	public PhantomBattleBuff GetPhantomBattleBuffConfig(int buffConfigId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleBuffById.GetConfig(buffConfigId, true).Value;
	}

	public PhantomBattleFactor GetPhantomBattleFactorConfig(int factorConfigId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleFactorById.GetConfig(factorConfigId, true).Value;
	}

	public IReadOnlyList<PhantomBattleFactor> GetPhantomBattleAllFactor()
	{
		return ConfigPhantomBattleFactorAll.GetConfigList(true);
	}

	public PhantomBattleEntry GetPhantomBattleEntryConfig(int entryId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleEntryById.GetConfig(entryId, true).Value;
	}

	public PhantomBattleCardElement GetPhantomBattleElementConfig(int elementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardElementById.GetConfig(elementId, true).Value;
	}

	public PhantomBattleCardEffect GetPhantomBattleEffectConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardEffectById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<PhantomBattleCardFilter> GetAllPhantomBattleCardFilter()
	{
		return ConfigPhantomBattleCardFilterAll.GetConfigList(true);
	}

	public PhantomBattleCardFilter GetPhantomBattleCardFilter(int filterId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardFilterById.GetConfig(filterId, true).Value;
	}

	public IReadOnlyList<PhantomBattleCardSlotSort> GetAllPhantomBattleCardSlotSort()
	{
		return ConfigPhantomBattleCardSlotSortAll.GetConfigList(true);
	}

	public PhantomBattleCardSlotSort GetPhantomBattleCardSlotSort(int sortId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardSlotSortById.GetConfig(sortId, true).Value;
	}

	public PhantomBattleActivity GetPhantomBattleActivityConfig(int activityId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleActivityByActivityId.GetConfig(activityId, true).Value;
	}

	public PhantomBattleChallenge GetPhantomBattleChallenge(int challengeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleChallengeById.GetConfig(challengeId, true).Value;
	}

	public IReadOnlyList<PhantomBattleBadge> GetAllPhantomBattleBadge()
	{
		return ConfigPhantomBattleBadgeAll.GetConfigList(true);
	}

	public PhantomBattleBadge GetPhantomBattleBadgeById(int badgeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleBadgeById.GetConfig(badgeId, true).Value;
	}

	public int GetPhantomBattleBadgeGroupIdById(int badgeId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadge phantomBattleBadgeById = GetPhantomBattleBadgeById(badgeId);
		return phantomBattleBadgeById.GroupId;
	}

	public PhantomBattleBadgeGroup GetPhantomBattleBadgeGroupById(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleBadgeGroupByGroupId.GetConfig(groupId, true).Value;
	}

	public PhantomBattleMasterTitle GetPhantomBattleMasterTitleById(int titleId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleMasterTitleById.GetConfig(titleId, true).Value;
	}

	public List<int> GetCardSkillList(PhantomBattleCard cardConfig, bool withActive, bool withPassive)
	{
		List<int> list = new List<int>();
		if (withActive)
		{
			int activeSkillId = cardConfig.ActiveSkillId;
			if (activeSkillId > 0)
			{
				list.Add(activeSkillId);
			}
		}
		if (withPassive)
		{
			list.AddRange(cardConfig.GetPassiveSkillIdBytes());
		}
		return list;
	}

	public PhantomBattleCardRole GetPhantomBattleCardRole(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardRoleById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<PhantomBattleCardRole> GetPhantomBattleCardRoleByActivityId(int activityId)
	{
		return ConfigPhantomBattleCardRoleByActivityId.GetConfigList(activityId, true);
	}

	public string GetDeckDefaultName()
	{
		return ConfigMultiTextLang.GetLocalTextNew("PhantomBattle_1038", (string)null);
	}

	public PhantomBattleNPC GetPhantomBattleNpc(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleNPCById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<PhantomBattleNPC> GetPhantomBattleNpcList(int npcGroupId)
	{
		return ConfigPhantomBattleNPCByGroupId.GetConfigList(npcGroupId, true);
	}

	public IReadOnlyList<PhantomBattleCardGroup> GetCardListByDeckConfigId(int deckConfigId)
	{
		return ConfigPhantomBattleCardGroupByGroupId.GetConfigList(deckConfigId, true);
	}

	public PhantomBattleCardGroupInfo GetDeckConfigInfo(int deckConfigId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleCardGroupInfoById.GetConfig(deckConfigId, true).Value;
	}

	public PhantomBattleChallenge GetPhantomBattleChallengeConfig(int challengeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleChallengeById.GetConfig(challengeId, true).Value;
	}

	public IReadOnlyList<PhantomBattleGym> GetPhantomBattleGymConfig(int activityId)
	{
		return ConfigPhantomBattleGymByActivityId.GetConfigList(activityId, true);
	}

	public int GetRepeatGymExpWeekLimitByLevel(int level)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomBattleWeekExpById.GetConfig(level, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PhantomBattleWeekExp valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.MaxWeekExp;
	}

	public Nullable GetPhantomBattleGymConfigByLevel(int activityId, int gymLevel)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomBattleGym item in GetPhantomBattleGymConfig(activityId))
		{
			PhantomBattleGym current = item;
			if (current.Level == gymLevel)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetPhantomBattleMasterLevelConfigById(int configId)
	{
		Nullable config = ConfigPhantomBattleMasterLevelById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "获取召唤师等级配置失败", new ReadOnlySpan<(string, object)>(("ConfigId", (object)configId)));
		}
		return config;
	}

	public Nullable GetPhantomBattleMasterLevelByLevelAndActivityId(int level, int activityId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomBattleMasterLevel config in ConfigPhantomBattleMasterLevelAll.GetConfigList(true))
		{
			PhantomBattleMasterLevel current = config;
			if (current.Level == level && current.ActivityId == activityId)
			{
				return current;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("level", level);
		buffer[1] = ("activityId", activityId);
		instance.Error((ELogModule)272, (ELogAuthor)72, "获取召唤师等级配置失败", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public List<PhantomBattleMasterLevel> GetPhantomBattleMasterLevelConfigByActivityId(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleMasterLevel> configList = ConfigPhantomBattleMasterLevelAll.GetConfigList(true);
		List<PhantomBattleMasterLevel> list = new List<PhantomBattleMasterLevel>();
		foreach (PhantomBattleMasterLevel item in configList)
		{
			PhantomBattleMasterLevel current = item;
			if (current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetPhantomBattleMasterLevelConfigByLevel(int activityId, int level)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomBattleMasterLevel config in ConfigPhantomBattleMasterLevelAll.GetConfigList(true))
		{
			PhantomBattleMasterLevel current = config;
			if (current.ActivityId == activityId && current.Level == level)
			{
				return current;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActivityId", activityId);
		buffer[1] = ("Level", level);
		instance.Error((ELogModule)272, (ELogAuthor)76, "获取召唤师等级配置失败", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public List<int> GetPhantomBattleChallengeIdListByGymId(int activityId, int gymId)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleChallenge> configList = ConfigPhantomBattleChallengeByActivityGymId.GetConfigList(activityId, gymId, true);
		if (configList == null || configList.Count <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", activityId);
			buffer[1] = ("GymId", gymId);
			instance.Warn((ELogModule)272, (ELogAuthor)76, "获取道馆的挑战列表失败，请检查PhantomBattleChallenge表", (ReadOnlySpan<(string, object)>)buffer);
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (PhantomBattleChallenge item in configList)
		{
			PhantomBattleChallenge current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public PhantomBattleCardReward GetPhantomBattleCardRewardById(int configId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomBattleCardRewardById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "获取卡牌奖励列表失败，请检查PhantomBattleCardReward表", new ReadOnlySpan<(string, object)>(("ConfigId", (object)config)));
		}
		return config.Value;
	}

	public PhantomBattleBadgeReward GetPhantomBattleBadgeRewardById(int configId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomBattleBadgeRewardById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "获取卡牌奖励列表失败，请检查PhantomBattleBadgeReward表", new ReadOnlySpan<(string, object)>(("ConfigId", (object)config)));
		}
		return config.Value;
	}

	private int RewardSortByFlagId(PhantomBattleBadgeReward configA, PhantomBattleBadgeReward configB)
	{
		int bitFlagId = configA.BitFlagId;
		int bitFlagId2 = configB.BitFlagId;
		return bitFlagId - bitFlagId2;
	}

	private int RewardSortByFlagId(PhantomBattleCardReward configA, PhantomBattleCardReward configB)
	{
		int bitFlagId = configA.BitFlagId;
		int bitFlagId2 = configB.BitFlagId;
		return bitFlagId - bitFlagId2;
	}

	public List<int> GetPhantomBattleCardRewardIdList(int activityId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardReward> configList = ConfigPhantomBattleCardRewardByActivityId.GetConfigList(activityId, true);
		if (configList == null || configList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)76, "获取卡牌奖励列表失败，请检查PhantomBattleCardReward表", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
			return new List<int>();
		}
		List<PhantomBattleCardReward> list = new List<PhantomBattleCardReward>(configList);
		list.Sort(RewardSortByFlagId);
		List<int> list2 = new List<int>();
		foreach (PhantomBattleCardReward item in list)
		{
			PhantomBattleCardReward current = item;
			list2.Add(current.Id);
		}
		return list2;
	}

	public List<int> GetPhantomBattleBadgeRewardIdList(int activityId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadgeReward> configList = ConfigPhantomBattleBadgeRewardByActivityId.GetConfigList(activityId, true);
		if (configList == null || configList.Count <= 0)
		{
			Log.Instance.Warn((ELogModule)272, (ELogAuthor)76, "获取卡牌奖励列表失败，请检查PhantomBattleBadgeReward表", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
			return new List<int>();
		}
		List<PhantomBattleBadgeReward> list = new List<PhantomBattleBadgeReward>(configList);
		list.Sort(RewardSortByFlagId);
		List<int> list2 = new List<int>();
		foreach (PhantomBattleBadgeReward item in list)
		{
			PhantomBattleBadgeReward current = item;
			list2.Add(current.Id);
		}
		return list2;
	}

	public List<int> GetQuicklyBuildDeckList(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = GetPhantomBattleActivityConfig(activityId);
		return new List<int>(phantomBattleActivityConfig.GetQuicklyBuildArray());
	}

	public int GetSlotLongPressTime(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.SlotLongPressTime;
	}

	public int GetSlotLongPressStartTime(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.SlotLongPressStartTime;
	}

	public int GetSlotLongPressEndTime(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.SlotLongPressEndTime;
	}

	public PhantomBattleDialog GetPhantomBattleDialog(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleDialogById.GetConfig(id, true).Value;
	}

	public int GetPhantomArenaOwnSpeakerId()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomArenaOwnSpeakerId").Value;
	}

	public int GetPhantomArenaOpponentSpeakerId()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomArenaOpponentSpeakerId").Value;
	}

	public int GetPhantomArenaCardCoreCost()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomBattleKeyCost").Value;
	}

	public int GetPhantomArenaRoundOverCheck()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomArenaRoundOverCheck").Value;
	}

	public PhantomBattleFourCTask GetPhantomArenaFourTask(int cardId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomBattleFourCTaskByCardId.GetConfig(cardId, true).Value;
	}

	public Nullable GetTaskConfigById(int taskId)
	{
		return ConfigPhantomBattleTaskByTaskId.GetConfig(taskId, true);
	}

	public Nullable GetSeqConfig(int instId)
	{
		return ConfigPhantomBattleWinSeqById.GetConfig(instId, true);
	}

	public Nullable GetTaskTabConfigById(int tabId)
	{
		return ConfigPhantomBattleTaskTabById.GetConfig(tabId, true);
	}

	public float GetCardSlotItemLongPressOffsetX()
	{
		if (!Info.Instance.IsInTouch())
		{
			return 0f;
		}
		return ConfigCommonParamById.GetFloatConfig("BvbVisionScrollerOffsetX").Value;
	}

	public float GetCardSlotItemLongPressOffsetY()
	{
		if (!Info.Instance.IsInTouch())
		{
			return 0f;
		}
		return ConfigCommonParamById.GetFloatConfig("BvbVisionScrollerOffsetY").Value;
	}

	public Nullable GetPhantomBattleChallengeByMarkId(int markId)
	{
		return ConfigPhantomBattleChallengeByMarkId.GetConfig(markId, true);
	}

	public Nullable GetPhantomBattleMapParamById(int id)
	{
		return ConfigPhantomBattleMapParamById.GetConfig(id, true);
	}

	public IReadOnlyList<PhantomBattleMapParam>? GetAllPhantomBattleMapParams()
	{
		return ConfigPhantomBattleMapParamAll.GetConfigList(true);
	}

	public IReadOnlyList<PhantomBattleMapParam>? GetPhantomBattleMapParamByMapId(int mapId)
	{
		return ConfigPhantomBattleMapParamByMapIdNew.GetConfigList(mapId, true);
	}

	public IReadOnlyList<PhantomBattleChallenge>? GetPhantomBattleChallengeByMapId(int mapId)
	{
		return ConfigPhantomBattleChallengeByMapId.GetConfigList(mapId, true);
	}

	public static PhantomArenaConfig GetOrCreateInstance()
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
		_Instance = new PhantomArenaConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
