using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

[Model(0)]
public class VersionPreheatModel : ModelBase
{
	public int? CurrentUsingVersionPreheatId;

	private Dictionary<int, bool>? QuestClickedCache;

	private bool? BonusClickedCache;

	private Dictionary<int, bool>? QuestPlayedCache;

	private bool? BonusPlayedCache;

	private VersionPreheatActivityContext ActivityContext;

	private VersionPreheatConfigContext ConfigContext;

	private static VersionPreheatModel? _Instance;

	public VersionPreheatActivityContext ActivityData => ActivityContext;

	public bool IsBonusAvailable
	{
		get
		{
			if (ActivityContext.QuestCache.Count == 0)
			{
				return false;
			}
			foreach (VersionPreheatQuestInfoCache value in ActivityContext.QuestCache.Values)
			{
				if (GetQuestStateById(value.Id) != EVersionPreheatQuestState.QuestCompleted)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool HasNewQuest
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			if (IsBonusAvailable && !IsBonusClicked())
			{
				return true;
			}
			foreach (PreheatSignRe item in ConfigContext.AllQuestCfg)
			{
				PreheatSignRe current = item;
				if (ActivityContext.QuestCache.TryGetValue(current.Id, out VersionPreheatQuestInfoCache _) && GetQuestStateById(current.Id) != EVersionPreheatQuestState.Lock && !IsQuestClickedById(current.Id))
				{
					return true;
				}
			}
			return false;
		}
	}

	public static VersionPreheatModel Instance => _Instance;

	protected override bool OnInit()
	{
		ActivityContext = new VersionPreheatActivityContext();
		ConfigContext = new VersionPreheatConfigContext();
		return true;
	}

	protected override bool OnClear()
	{
		ActivityContext.Dispose();
		return true;
	}

	public void SyncPreheatSignSurveyInfo(int id, PreheatSignSurveyInfo info)
	{
		ActivityContext.SyncPreheatSignSurveyInfo(id, info);
	}

	public void SyncPreheatRewardedState(int id)
	{
		ActivityContext.SyncPreheatRewardedState(id);
	}

	public int GetQuestIdById(int id)
	{
		return ConfigContext.GetQuestIdById(id);
	}

	public EVersionPreheatQuestState GetQuestStateById(int id)
	{
		if (ActivityContext.QuestCache.TryGetValue(id, out VersionPreheatQuestInfoCache value))
		{
			return GetQuestStateByQuestInfo(value);
		}
		return EVersionPreheatQuestState.Lock;
	}

	public List<VersionPreheatQuestData> BuildQuestDataList()
	{
		List<VersionPreheatQuestData> list = new List<VersionPreheatQuestData>();
		foreach (KeyValuePair<int, VersionPreheatQuestInfoCache> item2 in ActivityContext.QuestCache)
		{
			int key = item2.Key;
			VersionPreheatQuestInfoCache value = item2.Value;
			VersionPreheatQuestData item = new VersionPreheatQuestData
			{
				Id = key,
				State = GetQuestStateByQuestInfo(value),
				NumberTextId = "Preheating_Serial_Number",
				NumberTextArg = key.ToString().PadLeft(2, '0'),
				TitleTextId = ConfigContext.GetQuestTitleTextIdById(key),
				UnlockTimestamp = value.UnlockTimestamp
			};
			list.Add(item);
		}
		return list;
	}

	public VersionPreheatActivityInfoData BuildActivityInfoData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityContext.LocalConfig;
		VersionPreheatActivityInfoData versionPreheatActivityInfoData = new VersionPreheatActivityInfoData();
		VersionPreheatActivityTitleData versionPreheatActivityTitleData = new VersionPreheatActivityTitleData();
		object obj;
		Activity valueOrDefault;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = "";
		}
		versionPreheatActivityTitleData.TitleTextId = (string)obj;
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = localConfig.GetValueOrDefault();
			obj2 = valueOrDefault.DescTheme;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		versionPreheatActivityTitleData.SubTitleTextId = (string)obj2;
		versionPreheatActivityInfoData.TitleData = versionPreheatActivityTitleData;
		VersionPreheatActivityDescriptionData versionPreheatActivityDescriptionData = new VersionPreheatActivityDescriptionData();
		ref Nullable localConfig2 = ref ActivityContext.LocalConfig;
		object obj3;
		if (!localConfig2.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = localConfig2.GetValueOrDefault();
			obj3 = valueOrDefault.Desc;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		versionPreheatActivityDescriptionData.ContentTextId = (string)obj3;
		versionPreheatActivityInfoData.DescriptionData = versionPreheatActivityDescriptionData;
		versionPreheatActivityInfoData.RewardData = new VersionPreheatActivityRewardData
		{
			TitleId = "CollectActivity_reward",
			RewardList = ActivityContext.GetPreviewReward()
		};
		versionPreheatActivityInfoData.BottomData = new VersionPreheatActivityBottomData
		{
			Test = true
		};
		return versionPreheatActivityInfoData;
	}

	public VersionPreheatBonusData BuildBonusQuestData()
	{
		return new VersionPreheatBonusData
		{
			NumberTextId = "Preheating_Serial_Number",
			NumberTextArg = "7",
			ContentTextId = ConfigContext.BonusQuestContentTextId
		};
	}

	public VersionPreheatQuestDetailData BuildQuestDetailDataById(int id)
	{
		EVersionPreheatQuestState questStateById = GetQuestStateById(id);
		VersionPreheatQuestDetailVoteData voteData = null;
		if (questStateById >= EVersionPreheatQuestState.AfterVote)
		{
			voteData = BuildQuestDetailVoteDataById(id);
		}
		VersionPreheatQuestDetailChatData chatData = null;
		if (questStateById == EVersionPreheatQuestState.QuestCompleted)
		{
			chatData = BuildQuestDetailChatDataById(id, questStateById);
		}
		VersionPreheatQuestDetailRewardData rewardData = null;
		if (questStateById > EVersionPreheatQuestState.Lock && questStateById <= EVersionPreheatQuestState.AfterVote)
		{
			rewardData = BuildQuestDetailRewardDataById(id, questStateById);
		}
		return new VersionPreheatQuestDetailData
		{
			PersistentData = BuildQuestDetailPersistentDataById(id),
			VoteData = voteData,
			ChatData = chatData,
			RewardData = rewardData
		};
	}

	public VersionPreheatQuestDetailData BuildBonusDetailData()
	{
		return new VersionPreheatQuestDetailData
		{
			PersistentData = new VersionPreheatQuestDetailPersistentData
			{
				Index = 6,
				QuestPhotoPath = ConfigContext.BonusPhotoPath,
				QuestTitleTextId = ConfigContext.BonusQuestTitleTextId,
				QuestContentTextId = ConfigContext.BonusQuestContentTextId,
				QuestCrestIndex = ConfigContext.BonusCrestIndex,
				QuestSharePhotoPath = ConfigContext.BonusSharePhotoPath,
				CanShare = false
			},
			ChatData = BuildBonusDetailChatData(),
			BonusTextId = ConfigContext.BonusTextId
		};
	}

	public VersionPreheatVoteData BuildVoteDataById(int id)
	{
		return new VersionPreheatVoteData
		{
			TitleTextId = ConfigContext.GetVoteTitleTextIdById(id),
			ContentTextId = ConfigContext.GetVoteContentTextIdById(id),
			CrestIndex = ConfigContext.GetQuestCrestIndexById(id),
			LeftToggleData = new VersionPreheatVoteToggleData
			{
				Id = id,
				ContentTextId = ConfigContext.GetVoteLeftTipsTextIdById(id),
				ClickFunc = ActivityVersionPreheatController.Instance.HandleVoteClickAsync,
				ClickPassData = true
			},
			RightToggleData = new VersionPreheatVoteToggleData
			{
				Id = id,
				ContentTextId = ConfigContext.GetVoteRightTipsTextIdById(id),
				ClickFunc = ActivityVersionPreheatController.Instance.HandleVoteClickAsync,
				ClickPassData = false
			},
			ItemListData = ConfigContext.GetQuestRewardItemListById(id),
			IsLeftChosen = ActivityContext.IsLeftChosen(id)
		};
	}

	private EVersionPreheatQuestState GetQuestStateByQuestInfo(VersionPreheatQuestInfoCache cache)
	{
		if (TimeUtil.Instance.GetServerTimeStamp() < (double)cache.UnlockTimestamp)
		{
			return EVersionPreheatQuestState.Lock;
		}
		int preIdById = ConfigContext.GetPreIdById(cache.Id);
		if (preIdById > 0)
		{
			if (!ActivityContext.QuestCache.TryGetValue(preIdById, out VersionPreheatQuestInfoCache _))
			{
				return EVersionPreheatQuestState.Lock;
			}
			if (!ActivityVersionPreheatController.Instance.IsQuestFinishedById(preIdById))
			{
				return EVersionPreheatQuestState.Lock;
			}
		}
		if (ActivityVersionPreheatController.Instance.IsQuestFinishedById(cache.Id))
		{
			return EVersionPreheatQuestState.QuestCompleted;
		}
		if (cache.Rewarded)
		{
			return EVersionPreheatQuestState.AfterVote;
		}
		return EVersionPreheatQuestState.BeforeVote;
	}

	public bool IsQuestClickedById(int id)
	{
		if (QuestClickedCache == null)
		{
			QuestClickedCache = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.VersionPreheatToQuestClicked);
		}
		return QuestClickedCache?.GetValueOrDefault(id) ?? false;
	}

	public void SetQuestClickedById(int id)
	{
		if (QuestClickedCache == null)
		{
			QuestClickedCache = new Dictionary<int, bool>();
		}
		QuestClickedCache[id] = true;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VersionPreheatToQuestClicked, QuestClickedCache);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityContext.Id);
	}

	public bool IsQuestPlayedById(int id)
	{
		if (QuestPlayedCache == null)
		{
			QuestPlayedCache = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.VersionPreheatToQuestPlayed);
		}
		return QuestPlayedCache?.GetValueOrDefault(id) ?? false;
	}

	public void SetQuestPlayedById(int id)
	{
		if (QuestPlayedCache == null)
		{
			QuestPlayedCache = new Dictionary<int, bool>();
		}
		QuestPlayedCache[id] = true;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VersionPreheatToQuestPlayed, QuestPlayedCache);
	}

	public bool IsBonusClicked()
	{
		if (!BonusClickedCache.HasValue)
		{
			BonusClickedCache = LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.VersionPreheatBonusClicked);
		}
		return BonusClickedCache == true;
	}

	public void SetBonusClicked()
	{
		if (!BonusClickedCache.HasValue)
		{
			BonusClickedCache = true;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VersionPreheatBonusClicked, BonusClickedCache.Value);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityContext.Id);
	}

	public bool IsBonusPlayed()
	{
		if (!BonusPlayedCache.HasValue)
		{
			BonusPlayedCache = LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.VersionPreheatBonusPlayed);
		}
		return BonusPlayedCache == true;
	}

	public void SetBonusPlayed()
	{
		if (!BonusPlayedCache.HasValue)
		{
			BonusPlayedCache = true;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.VersionPreheatBonusPlayed, BonusPlayedCache.Value);
	}

	private VersionPreheatQuestDetailPersistentData BuildQuestDetailPersistentDataById(int id)
	{
		VersionPreheatConfigContext configContext = ConfigContext;
		bool flag = ActivityContext.IsRewardedById(id);
		return new VersionPreheatQuestDetailPersistentData
		{
			Index = id - 1,
			QuestPhotoPath = configContext.GetQuestPhotoPathById(id),
			QuestTitleTextId = configContext.GetQuestTitleTextIdById(id),
			QuestContentTextId = (flag ? configContext.GetQuestAfterThemeTextIdById(id) : configContext.GetQuestBeforeThemeTextIdById(id)),
			QuestCrestIndex = configContext.GetQuestCrestIndexById(id),
			QuestSharePhotoPath = configContext.GetQuestSharePhotoPathById(id),
			CanShare = (GetQuestStateById(id) == EVersionPreheatQuestState.QuestCompleted)
		};
	}

	private VersionPreheatQuestDetailVoteData BuildQuestDetailVoteDataById(int id)
	{
		long voteLeftCountById = ActivityContext.GetVoteLeftCountById(id);
		long voteRightCountById = ActivityContext.GetVoteRightCountById(id);
		float num = 0f;
		float num2 = 0f;
		if (voteLeftCountById == voteRightCountById)
		{
			num = 0.5f;
			num2 = 0.5f;
		}
		else
		{
			num = (float)voteLeftCountById / (float)(voteLeftCountById + voteRightCountById);
			num2 = (float)voteRightCountById / (float)(voteLeftCountById + voteRightCountById);
		}
		int num3 = (int)Math.Round(num * 100f);
		int num4 = 100 - num3;
		return new VersionPreheatQuestDetailVoteData
		{
			LeftNormalized = num,
			RightNormalized = num2,
			LeftPercentageText = num3 + "%",
			RightPercentageText = num4 + "%",
			LeftThemeTextId = ConfigContext.GetVoteLeftThemeTextIdById(id),
			RightThemeTextId = ConfigContext.GetVoteRightThemeTextIdById(id),
			IsLeftChosen = (ActivityContext.IsLeftChosen(id) == true)
		};
	}

	private VersionPreheatQuestDetailChatData BuildQuestDetailChatDataById(int id, EVersionPreheatQuestState state)
	{
		VersionPreheatQuestDetailChatData selfChatData = BuildQuestDetailSelfChatDataById(id, state);
		return new VersionPreheatQuestDetailChatData
		{
			NpcContentTextId = ConfigContext.GetNpcContentTextIdById(id),
			NpcIconPath = ConfigContext.GetNpcIconPathById(id),
			SelfChatData = selfChatData
		};
	}

	private VersionPreheatQuestDetailChatData BuildBonusDetailChatData()
	{
		return new VersionPreheatQuestDetailChatData
		{
			NpcContentTextId = ConfigContext.BonusNpcContentTextId,
			NpcIconPath = ConfigContext.BonusNpcIconPath
		};
	}

	private VersionPreheatQuestDetailChatData? BuildQuestDetailSelfChatDataById(int id, EVersionPreheatQuestState state)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (state < EVersionPreheatQuestState.AfterVote)
		{
			return null;
		}
		int id2 = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? 1501 : 1502);
		VersionPreheatQuestDetailChatData versionPreheatQuestDetailChatData = new VersionPreheatQuestDetailChatData();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id2);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		if (obj == null)
		{
			obj = "";
		}
		versionPreheatQuestDetailChatData.NpcIconPath = (string)obj;
		versionPreheatQuestDetailChatData.NpcContentTextId = ConfigContext.GetSelfChatContentTextIdById(id);
		return versionPreheatQuestDetailChatData;
	}

	private VersionPreheatQuestDetailRewardData BuildQuestDetailRewardDataById(int id, EVersionPreheatQuestState state)
	{
		return new VersionPreheatQuestDetailRewardData
		{
			QuestContentTextId = ConfigContext.GetQuestContentTextIdById(id),
			ItemListData = ConfigContext.GetQuestRewardItemListById(id),
			IsReceived = (state == EVersionPreheatQuestState.AfterVote),
			ClickFunc = ActivityVersionPreheatController.Instance.HandleQuestDetailClickInReward,
			ClickPassData = ConfigContext.GetQuestIdById(id)
		};
	}

	public static VersionPreheatModel GetOrCreateInstance()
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
		_Instance = new VersionPreheatModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VersionPreheatModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
