using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.PhantomArena;

[Model(0)]
public class PhantomArenaModel : ModelBase
{
	public List<int> RoleUnlockQueue = new List<int>();

	public List<int> BadgeUnlockQueue = new List<int>();

	public List<int> CardUnlockQueue = new List<int>();

	public List<int> CardOutlookUnlockQueue = new List<int>();

	public bool EntranceOpenQueue;

	private PhantomArenaActivityData? PermanentPhantomArenaActivityDataInner;

	private static PhantomArenaModel? _Instance;

	public static PhantomArenaModel Instance => _Instance;

	public PhantomArenaActivityData? GetPermanentPhantomArenaActivityData()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (PermanentPhantomArenaActivityDataInner == null)
		{
			foreach (ActivityBaseData value in ActivityModel.Instance.GetAllActivityMap().Values)
			{
				if ((int)value.Type == 70)
				{
					PermanentPhantomArenaActivityDataInner = Instance.GetPhantomArenaActivityData(value.Id);
					break;
				}
			}
		}
		return PermanentPhantomArenaActivityDataInner;
	}

	public PhantomArenaActivityData GetPhantomArenaActivityData(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as PhantomArenaActivityData;
	}

	public bool GetActivityUnlock(int activityId)
	{
		if (activityId <= 0)
		{
			return false;
		}
		return GetPhantomArenaActivityData(activityId).IsUnLock();
	}

	public bool IsNewPhantomArenaActivity(int activityId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		return (int)GetPhantomArenaActivityData(activityId).Type == 70;
	}

	public bool CanCardUnlock(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		if (!phantomBattleCardConfig.EnableBuy)
		{
			return false;
		}
		OneItemConfig[] array = phantomBattleCardConfig.UnlockConsumeItems();
		for (int i = 0; i < array.Length; i++)
		{
			OneItemConfig val = array[i];
			if (InventoryModel.Instance.GetItemCountByConfigId(val.ItemId) < val.Count)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCardUnlock(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		int activityId = phantomBattleCardConfig.ActivityId;
		return GetPhantomArenaActivityData(activityId).IsCardUnlock(cardId);
	}

	public bool IsCardOutlookUnlock(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		int activityId = phantomBattleCardConfig.ActivityId;
		return GetPhantomArenaActivityData(activityId).IsCardOutlookUnlock(cardId);
	}

	public bool IsBadgeUnlock(int badgeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(badgeId);
		int activityId = phantomBattleBadgeById.ActivityId;
		return GetPhantomArenaActivityData(activityId).IsBadgeUnlock(badgeId);
	}

	public void OnCardOutlookUnlock(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		int activityId = phantomBattleCardConfig.ActivityId;
		GetPhantomArenaActivityData(activityId).OnCardOutlookUnlock(cardId);
	}

	public void AddCardListByNotify(PhantomBattleCardInfoUpdateNotify notify)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardInfo> phantomBattleCardInfos = (IReadOnlyList<PhantomBattleCardInfo>)notify.PhantomBattleCardInfos;
		int phantomBattleCardId = phantomBattleCardInfos[0].PhantomBattleCardId;
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(phantomBattleCardId);
		int activityId = phantomBattleCardConfig.ActivityId;
		PhantomBattleCardInfo[] array = new PhantomBattleCardInfo[phantomBattleCardInfos.Count];
		for (int i = 0; i < phantomBattleCardInfos.Count; i++)
		{
			array[i] = phantomBattleCardInfos[i];
		}
		GetPhantomArenaActivityData(activityId).AddCardListByNotify(array);
	}

	public int GetActivityIdByRoleId(int roleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
		return phantomBattleCardRole.ActivityId;
	}

	public void AddRoleByNotify(PhantomBattleRoleInfoUpdateNotify notify)
	{
		IReadOnlyList<PhantomBattleRoleInfo> phantomBattleRoleInfos = (IReadOnlyList<PhantomBattleRoleInfo>)notify.PhantomBattleRoleInfos;
		int activityIdByRoleId = GetActivityIdByRoleId(phantomBattleRoleInfos[0].PhantomBattleRoleId);
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityIdByRoleId);
		foreach (PhantomBattleRoleInfo item in phantomBattleRoleInfos)
		{
			phantomArenaActivityData.AddRoleInfo(item);
		}
	}

	public void OnRoleReward(int roleId)
	{
		int activityIdByRoleId = GetActivityIdByRoleId(roleId);
		GetPhantomArenaActivityData(activityIdByRoleId).OnRoleReward(roleId);
	}

	public void UpdateDeckList(IReadOnlyList<PhantomBattleCardGroupInfo> cardGroupInfo, int activityId)
	{
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		PhantomBattleCardGroupInfo[] array = new PhantomBattleCardGroupInfo[cardGroupInfo.Count];
		for (int i = 0; i < cardGroupInfo.Count; i++)
		{
			array[i] = cardGroupInfo[i];
		}
		phantomArenaActivityData.UpdateProtocolDeckInfoList(array);
	}

	public void AddProtocolDeckInfo(PhantomBattleCardGroupInfo cardGroupInfo, int activityId)
	{
		GetPhantomArenaActivityData(activityId).AddProtocolDeckInfo(cardGroupInfo);
	}

	public void UpdateProtocolDeckInfo(PhantomBattleCardGroupInfo cardGroupInfo, int activityId)
	{
		GetPhantomArenaActivityData(activityId).UpdateProtocolDeckInfo(cardGroupInfo);
	}

	public int GetDustItemId(int activityId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.DustItemId;
	}

	public int GetExpItemId(int activityId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.ExpItemId;
	}

	public int GetPointsItemId(int activityId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.Integration;
	}

	public int GetRewardItemId(int activityId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.RewardItemId;
	}

	public List<T> FilterCardList<T>(List<T> cardInfoList, CardFilterContext filterContext) where T : CardFilterInfo
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		List<T> list = new List<T>();
		int costFilter = (int)filterContext.CostFilter;
		PhantomBattleCardFilter phantomBattleCardFilter = PhantomArenaConfig.Instance.GetPhantomBattleCardFilter(costFilter);
		IReadOnlyList<int> readOnlyList = phantomBattleCardFilter.CostList();
		foreach (T cardInfo in cardInfoList)
		{
			if (!filterContext.IncludeLocked && cardInfo.IsLocked)
			{
				continue;
			}
			ECardTabType elementFilter = filterContext.ElementFilter;
			if (elementFilter != ECardTabType.All && Array.IndexOf(PhantomArenaDefine.cardTabTypeToFilterElementList[elementFilter], (ECardElement)cardInfo.Element) < 0)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				if (readOnlyList[i] == cardInfo.Cost)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(cardInfo);
			}
		}
		return list;
	}

	public void SortCardSlotList<T>(List<T> cardSlotInfoList, CardSlotSortContext sortContext) where T : CardSlotSortInfo
	{
		TCardSlotSortFunc sortFunc = PhantomArenaDefine.cardSlotSortTypeToSortFunc[sortContext.SortType];
		cardSlotInfoList.Sort((T a, T b) => CompareCardSlot(a, b, sortFunc, sortContext.IsAscending));
	}

	public int CompareCardSlot(CardSlotSortInfo a, CardSlotSortInfo b, TCardSlotSortFunc sortFunc, bool isAscending)
	{
		int num = sortFunc(a, b);
		if (num == 0)
		{
			num = PhantomArenaDefine.cardSlotDefaultSortFunc(a, b);
		}
		int num2 = (isAscending ? 1 : (-1));
		return num * num2;
	}

	public ECardFaceType GetCardFaceType(int cardId)
	{
		if (IsCardOutlookUnlock(cardId) && CheckCardSpineConfigValid(cardId))
		{
			return ECardFaceType.Spine;
		}
		return ECardFaceType.Texture;
	}

	public bool CheckCardSpineConfigValid(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		if (!StringUtils.IsEmpty(phantomBattleCardConfig.SpineAtlas))
		{
			return !StringUtils.IsEmpty(phantomBattleCardConfig.SpineSkeleton);
		}
		return false;
	}

	public CardSpineData CreateCardSpineData(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		return new CardSpineData
		{
			CardSpineAtlasPath = phantomBattleCardConfig.SpineAtlas,
			CardSpineSkeletonPath = phantomBattleCardConfig.SpineSkeleton,
			AnimationName = ECardSpineAnimation.Idle,
			IsLoop = true
		};
	}

	public PhantomBattleChallengeInfo? GetChallengeData(int challengeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		int activityId = phantomBattleChallenge.ActivityId;
		return GetPhantomArenaActivityData(activityId).GetChallengeInfoById(challengeId);
	}

	public PhantomBattleChallengeInfo? GetPermanentChallengeData(int challengeId)
	{
		return GetPermanentPhantomArenaActivityData()?.GetChallengeInfoById(challengeId);
	}

	public int GetLastUsedCardRoleId(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetLastUsedCardRoleId();
	}

	public void SetLastUsedCardDeckServerId(int deckServerId, int activityId)
	{
		GetPhantomArenaActivityData(activityId).SetLastUsedDeckServerId(deckServerId);
	}

	public int GetLastUsedCardDeckServerId(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetLastUsedDeckServerId();
	}

	public DeckInfo? GetDeckByDeckId(int deckId, int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetClientDeckInfo(deckId);
	}

	public List<DeckInfo> CreateEditableDeckListFromProtocolData(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).CreateDeckInfoListFromProtocol();
	}

	public DeckInfo CreateDeckInfoFromDeckConfigId(int deckConfigId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardGroup> cardListByDeckConfigId = PhantomArenaConfig.Instance.GetCardListByDeckConfigId(deckConfigId);
		PhantomBattleCardGroupInfo deckConfigInfo = PhantomArenaConfig.Instance.GetDeckConfigInfo(deckConfigId);
		DeckInfo deckInfo = new DeckInfo();
		string deckName = ConfigMultiTextLang.GetLocalTextNew(deckConfigInfo.Name, (string)null) ?? "";
		deckInfo.SetDeckName(deckName);
		deckInfo.SetDeckConfigId(deckConfigId);
		deckInfo.SetElementCountLimit(deckConfigInfo.ElementCountLimit);
		deckInfo.SetCoreCardCountLimit(deckConfigInfo.CoreCardCountLimit);
		deckInfo.SetFieldCardCountLimit(deckConfigInfo.FieldCardCountLimit);
		deckInfo.SetItemCardCountLimit(deckConfigInfo.ItemCardCountLimit);
		deckInfo.SetNormalCardCountLimit(deckConfigInfo.NormalCardCountLimit);
		deckInfo.SetCoreCost(PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost());
		foreach (PhantomBattleCardGroup item in cardListByDeckConfigId)
		{
			PhantomBattleCardGroup current = item;
			int cardId = current.CardId;
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
			AddCardContext context = new AddCardContext
			{
				CardId = cardId,
				Cost = phantomBattleCardConfig.Cost,
				Element = phantomBattleCardConfig.Element,
				MaxCount = phantomBattleCardConfig.CardGroupNum,
				AddCount = current.Num,
				CardType = (ECardType)phantomBattleCardConfig.Type
			};
			EAddCardResult eAddCardResult = deckInfo.AddCard(context);
			if (eAddCardResult != EAddCardResult.Success)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("deckConfigId", deckConfigId);
				buffer[1] = ("cardId", cardId);
				buffer[2] = ("result", eAddCardResult);
				instance.Error((ELogModule)269, (ELogAuthor)44, "从配置表中创建卡组时，添加卡牌失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		return deckInfo;
	}

	public DeckInfo CreateEmptyTempDeckInfo(int activityId)
	{
		DeckInfo deckInfo = GetPhantomArenaActivityData(activityId).CreateClientDeckInfo();
		deckInfo.SetDeckServerId(-100);
		string deckName = ConfigMultiTextLang.GetLocalTextNew("PhantomBattle_1038", (string)null) ?? "";
		deckInfo.SetDeckName(deckName);
		return deckInfo;
	}

	public int GetUnlockCardCountInDeck(DeckInfo deck)
	{
		int num = 0;
		foreach (DeckCardSlotInfo cardSlot in deck.GetCardSlotList())
		{
			int cardId = cardSlot.CardId;
			if (IsCardUnlock(cardId))
			{
				num += cardSlot.Count;
			}
		}
		return num;
	}

	public List<int> GetPhantomBattleGymLevelList(int activityId, bool? noRepeat = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleGym> phantomBattleGymConfig = PhantomArenaConfig.Instance.GetPhantomBattleGymConfig(activityId);
		List<int> list = new List<int>();
		foreach (PhantomBattleGym item in phantomBattleGymConfig)
		{
			PhantomBattleGym current = item;
			if (noRepeat != true || !current.IfRepeat)
			{
				list.Add(current.Level);
			}
		}
		return list;
	}

	public Nullable GetPhantomBattleGymConfigByLevel(int gymLevel, int activityId)
	{
		return PhantomArenaConfig.Instance.GetPhantomBattleGymConfigByLevel(activityId, gymLevel);
	}

	public EChallengeState GetChallengeStateById(int challengeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		int activityId = phantomBattleChallenge.ActivityId;
		PhantomBattleChallengeInfo challengeInfoById = GetPhantomArenaActivityData(activityId).GetChallengeInfoById(challengeId);
		if (challengeInfoById == null || !challengeInfoById.IsUnlock)
		{
			return EChallengeState.Lock;
		}
		PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
		if (phantomBattleChallengeConfig.IsReChallenge && !GetRepeatChallengeOpen(challengeId))
		{
			return EChallengeState.Lock;
		}
		if (!challengeInfoById.IsPassRewarded)
		{
			return EChallengeState.Pending;
		}
		return EChallengeState.Finish;
	}

	public EChallengeState GetPermanentChallengeStateById(int challengeId)
	{
		PhantomBattleChallengeInfo val = GetPermanentPhantomArenaActivityData()?.GetChallengeInfoById(challengeId);
		if (val == null || !val.IsUnlock)
		{
			return EChallengeState.Lock;
		}
		if (!val.IsPassRewarded)
		{
			return EChallengeState.Pending;
		}
		return EChallengeState.Finish;
	}

	public void UpdateChallengeInfoByNotify(PhantomBattleChallengeInfoUpdateNotify notify)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int phantomBattleChallengeId = notify.PhantomBattleChallengeInfos[0].PhantomBattleChallengeId;
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(phantomBattleChallengeId);
		int activityId = phantomBattleChallenge.ActivityId;
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		PhantomBattleChallengeInfo[] array = new PhantomBattleChallengeInfo[notify.PhantomBattleChallengeInfos.Count];
		notify.PhantomBattleChallengeInfos.CopyTo(array, 0);
		phantomArenaActivityData.UpdateChallengeInfoList(array);
	}

	public void UpdateChallengeInfoBySettleResult(int challengeId, bool isUnLock, bool hasPass, bool isUnCover)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		int activityId = phantomBattleChallenge.ActivityId;
		GetPhantomArenaActivityData(activityId).UpdateChallengeInfoById(challengeId, isUnLock, hasPass, isUnCover);
	}

	public bool IsChallengeLock(int challengeId)
	{
		return GetChallengeStateById(challengeId) == EChallengeState.Lock;
	}

	public bool IsGymLock(int gymLevel, int activityId)
	{
		List<GymChallengeData> challengeStateListByGymLevel = GetChallengeStateListByGymLevel(gymLevel, activityId);
		return challengeStateListByGymLevel.Count <= 0 || challengeStateListByGymLevel[0].State == EChallengeState.Lock;
	}

	private static void MigrateLocalGymState(ELocalStoragePlayerKey localKey, int cacheKey)
	{
		Dictionary<int, List<int>> player = LocalStorage.GetPlayer<Dictionary<int, List<int>>>(localKey);
		if (player == null)
		{
			return;
		}
		bool flag = true;
		foreach (var (num2, list2) in player)
		{
			if (ActivityModel.Instance.GetActivityById(num2) == null)
			{
				flag = false;
				continue;
			}
			foreach (int item in list2)
			{
				ActivityModel.Instance.SaveActivityData(num2, cacheKey, item % 100, item / 100, 1);
			}
		}
		if (flag)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete((EClientStorageSystemIdType)1, localKey);
		}
	}

	private static bool IsGymCheckedInActivityCache(int gymLevel, int activityId, int cacheKey)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) == null)
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(activityId, 0, cacheKey, gymLevel % 100, gymLevel / 100) == 1;
	}

	private static void SetGymCheckedInActivityCache(int gymLevel, int activityId, int cacheKey)
	{
		if (ActivityModel.Instance.GetActivityById(activityId) != null)
		{
			ActivityModel.Instance.SaveActivityData(activityId, cacheKey, gymLevel % 100, gymLevel / 100, 1);
		}
	}

	public bool IsGymUnlockChecked(int gymLevel, int activityId)
	{
		MigrateLocalGymState(ELocalStoragePlayerKey.PhantomArenaEntranceGymCheck, 2);
		return IsGymCheckedInActivityCache(gymLevel, activityId, 2);
	}

	public void SetGymUnlockChecked(int gymLevel, int activityId)
	{
		MigrateLocalGymState(ELocalStoragePlayerKey.PhantomArenaEntranceGymCheck, 2);
		SetGymCheckedInActivityCache(gymLevel, activityId, 2);
	}

	public void UpdateMasterInfoByNotify(PhantomBattleMasterInfoNotify notify)
	{
		PhantomBattleMasterInfo phantomBattleMasterInfo = notify.PhantomBattleMasterInfo;
		if (phantomBattleMasterInfo != null)
		{
			GetPhantomArenaActivityData(notify.ActivityId).UpdateMasterInfo(phantomBattleMasterInfo);
		}
	}

	public int GetMasterLevel(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetMasterLevel();
	}

	public int GetMasterTitleId(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetMasterTitleId();
	}

	public int GetMasterTitleIdByLevel(int level, int activityId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleMasterLevel value = GetMasterLevelConfig(level, activityId).Value;
		return value.TitleId;
	}

	public Nullable GetMasterLevelConfig(int level, int activityId)
	{
		return PhantomArenaConfig.Instance.GetPhantomBattleMasterLevelConfigByLevel(activityId, level);
	}

	public bool GetMasterLevelRewardIfTaken(int level, int activityId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (activityId <= 0)
		{
			return false;
		}
		Nullable masterLevelConfig = GetMasterLevelConfig(level, activityId);
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		PhantomBattleMasterLevel value = masterLevelConfig.Value;
		return phantomArenaActivityData.GetMasterLevelRewardIfTaken(value.Id);
	}

	public bool GetMasterLevelRewardCanTake(int level, int activityId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleMasterLevel value = GetMasterLevelConfig(level, activityId).Value;
		int expNeed = value.ExpNeed;
		int masterExpNow = GetMasterExpNow(activityId);
		if (GetMasterLevelRewardList(level, activityId).Count != 0 && masterExpNow >= expNeed)
		{
			return !GetMasterLevelRewardIfTaken(level, activityId);
		}
		return false;
	}

	public List<TItem> GetMasterLevelRewardList(int level, int activityId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleMasterLevel value = GetMasterLevelConfig(level, activityId).Value;
		int normalDropId = value.NormalDropId;
		if (normalDropId <= 0)
		{
			return new List<TItem>();
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(normalDropId);
	}

	public List<PhantomBattleMasterLevel> GetPhantomBattleMasterLevelConfigList(int activityId)
	{
		return new List<PhantomBattleMasterLevel>(PhantomArenaConfig.Instance.GetPhantomBattleMasterLevelConfigByActivityId(activityId));
	}

	public int GetMasterExpNextNeed(int activityId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int masterLevel = GetMasterLevel(activityId);
		Nullable phantomBattleMasterLevelConfigByLevel = PhantomArenaConfig.Instance.GetPhantomBattleMasterLevelConfigByLevel(activityId, masterLevel);
		PhantomBattleMasterLevel value = phantomBattleMasterLevelConfigByLevel.Value;
		int expNeed = value.ExpNeed;
		value = phantomBattleMasterLevelConfigByLevel.Value;
		return expNeed + value.ExpNext;
	}

	public int GetMasterExpNow(int activityId, bool? canOverflow = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int masterExp = GetPhantomArenaActivityData(activityId).GetMasterExp();
		if (canOverflow == true)
		{
			return masterExp;
		}
		int masterLevelMax = GetMasterLevelMax(activityId);
		PhantomBattleMasterLevel value = GetMasterLevelConfig(masterLevelMax, activityId).Value;
		int expNeed = value.ExpNeed;
		if (masterExp < expNeed)
		{
			return masterExp;
		}
		return expNeed;
	}

	public int GetMasterExpWeek(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetMasterExpWeek();
	}

	private List<int> GetChallengeIdListByGymLevel(int gymLevel, int activityId)
	{
		return new List<int>(PhantomArenaConfig.Instance.GetPhantomBattleChallengeIdListByGymId(activityId, gymLevel));
	}

	public List<GymChallengeData> GetChallengeStateListByGymLevel(int gymLevel, int activityId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<int> challengeIdListByGymLevel = GetChallengeIdListByGymLevel(gymLevel, activityId);
		Nullable phantomBattleGymConfigByLevel = GetPhantomBattleGymConfigByLevel(gymLevel, activityId);
		if (phantomBattleGymConfigByLevel.HasValue)
		{
			PhantomBattleGym value = phantomBattleGymConfigByLevel.Value;
			if (value.IfRepeat && challengeIdListByGymLevel.Count != 2)
			{
				Log.Instance.Error((ELogModule)269, (ELogAuthor)76, "错误的复刷道馆难度数量", new ReadOnlySpan<(string, object)>(("配置数量", (object)challengeIdListByGymLevel.Count)));
			}
		}
		List<GymChallengeData> list = new List<GymChallengeData>();
		for (int i = 0; i < challengeIdListByGymLevel.Count; i++)
		{
			int num = challengeIdListByGymLevel[i];
			EChallengeState challengeStateById = GetChallengeStateById(num);
			GymChallengeData item = new GymChallengeData
			{
				Id = num,
				State = challengeStateById,
				IsLast = (i == challengeIdListByGymLevel.Count - 1)
			};
			list.Add(item);
		}
		return list;
	}

	public int GetFinishedChallengeCount(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetFinishedChallengeCount();
	}

	public int GetPermanentFinishedChallengeCount(int mapId)
	{
		Dictionary<int, List<int>> dictionary = GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(mapId);
		if (dictionary == null)
		{
			return 0;
		}
		int num = 0;
		foreach (List<int> value in dictionary.Values)
		{
			foreach (int item in value)
			{
				if (GetPermanentChallengeStateById(item) == EChallengeState.Finish)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetPermanentAllChallengeCount(int mapId)
	{
		Dictionary<int, List<int>> dictionary = GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(mapId);
		if (dictionary == null)
		{
			return 0;
		}
		int num = 0;
		foreach (List<int> value in dictionary.Values)
		{
			num += value.Count;
		}
		return num;
	}

	public bool GetMapUnlock(int mapId)
	{
		Dictionary<int, List<int>> dictionary = GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(mapId);
		if (dictionary == null)
		{
			return false;
		}
		bool result = false;
		foreach (List<int> value in dictionary.Values)
		{
			foreach (int item in value)
			{
				if (GetPermanentChallengeStateById(item) != EChallengeState.Lock)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool GetRepeatChallengeOpen(int challengeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		if (!phantomBattleChallenge.IsReChallenge)
		{
			return false;
		}
		if (!phantomBattleChallenge.EnableCheckReChallengeFunc)
		{
			return true;
		}
		PhantomBattleActivity value = new Nullable(PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(phantomBattleChallenge.ActivityId)).Value;
		if (!value.FuncOpenChallenge().TryGetValue(challengeId, out var value2))
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)88, "复刷挑战未配置功能开关", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)challengeId)));
			return false;
		}
		return FunctionModel.Instance.IsOpen(value2);
	}

	public List<TItem> GetFirstRewardListByChallengeId(int challengeId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		DropPackage value = ConfigDropPackageById.GetConfig(phantomBattleChallenge.FirstPassDropId, true).Value;
		foreach (KeyValuePair<int, int> item2 in value.DropPreview())
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		return list;
	}

	public List<TItem> GetRewardListByChallengeId(int challengeId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		EChallengeState challengeStateById = GetChallengeStateById(challengeId);
		if (phantomBattleChallenge.IsReChallenge || challengeStateById == EChallengeState.Finish)
		{
			foreach (KeyValuePair<int, int> item3 in phantomBattleChallenge.PassDropId())
			{
				TItem item = new TItem(new InventoryDefine.GetItemData(item3.Key, 0), item3.Value);
				list.Add(item);
			}
		}
		else
		{
			Nullable config = ConfigDropPackageById.GetConfig(phantomBattleChallenge.FirstPassDropId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.DropPreview();
			}
			if (obj == null)
			{
				obj = new Dictionary<int, int>();
			}
			foreach (KeyValuePair<int, int> item4 in (Dictionary<int, int>)obj)
			{
				TItem item2 = new TItem(new InventoryDefine.GetItemData(item4.Key, 0), item4.Value);
				list.Add(item2);
			}
		}
		return list;
	}

	public List<TItem> GetPermanentRewardListByChallengeId(int challengeId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		EChallengeState permanentChallengeStateById = GetPermanentChallengeStateById(challengeId);
		if (phantomBattleChallenge.IsReChallenge && permanentChallengeStateById == EChallengeState.Finish)
		{
			foreach (KeyValuePair<int, int> item3 in phantomBattleChallenge.PassDropId())
			{
				TItem item = new TItem(new InventoryDefine.GetItemData(item3.Key, 0), item3.Value);
				list.Add(item);
			}
		}
		else
		{
			Nullable config = ConfigDropPackageById.GetConfig(phantomBattleChallenge.FirstPassDropId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.DropPreview();
			}
			if (obj == null)
			{
				obj = new Dictionary<int, int>();
			}
			foreach (KeyValuePair<int, int> item4 in (Dictionary<int, int>)obj)
			{
				TItem item2 = new TItem(new InventoryDefine.GetItemData(item4.Key, 0), item4.Value);
				list.Add(item2);
			}
		}
		return list;
	}

	public List<MasterLevelData> GetMasterLevelData(int activityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int masterLevelMax = GetMasterLevelMax(activityId);
		List<PhantomBattleMasterLevel> phantomBattleMasterLevelConfigList = GetPhantomBattleMasterLevelConfigList(activityId);
		List<MasterLevelData> list = new List<MasterLevelData>();
		foreach (PhantomBattleMasterLevel item2 in phantomBattleMasterLevelConfigList)
		{
			PhantomBattleMasterLevel current = item2;
			MasterLevelData item = new MasterLevelData
			{
				Level = current.Level,
				ExpLevel = current.ExpNeed,
				ExpNext = current.ExpNext,
				IsMax = (current.Level >= masterLevelMax)
			};
			list.Add(item);
		}
		return list;
	}

	public List<MasterLevelDescData> GetMasterLevelDescData(int level, int activityId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleMasterLevel value = GetMasterLevelConfig(level, activityId).Value;
		string[] array = value.Desc();
		int masterLevel = GetMasterLevel(activityId);
		List<MasterLevelDescData> list = new List<MasterLevelDescData>();
		foreach (string item2 in (IEnumerable<string>)array)
		{
			MasterLevelDescData item = new MasterLevelDescData
			{
				Level = level,
				StringId = item2,
				IsDone = (masterLevel >= level)
			};
			list.Add(item);
		}
		return list;
	}

	public int GetMasterLevelMax(int activityId)
	{
		return ((IReadOnlyCollection<PhantomBattleMasterLevel>)PhantomArenaConfig.Instance.GetPhantomBattleMasterLevelConfigByActivityId(activityId)).Count;
	}

	public void UpdateMasterLevelByConfigIds(IEnumerable<int> levelConfigIds, int activityId)
	{
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		foreach (int levelConfigId in levelConfigIds)
		{
			phantomArenaActivityData.UpdateMasterLevelByConfigId(levelConfigId);
		}
	}

	public List<int> GetCardItemIdInBattleResult(PhantomBattleSettleReward reward)
	{
		RepeatedField<PhantomBattleReward> reward2 = reward.Reward;
		List<int> list = new List<int>();
		foreach (PhantomBattleReward item in (IEnumerable<PhantomBattleReward>)reward2)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(item.ItemId);
			if (itemConfigData != null && itemConfigData.ItemType == InventoryDefine.EItemType.PhantomArenaCard)
			{
				list.Add(item.ItemId);
			}
		}
		return list;
	}

	public List<RewardItemData> GetRewardItemDataInBattleResult(PhantomBattleSettleReward? reward, int activityId)
	{
		List<RewardItemData> list = new List<RewardItemData>();
		if (reward == null)
		{
			return list;
		}
		foreach (PhantomBattleReward item2 in (IEnumerable<PhantomBattleReward>)reward.Reward)
		{
			if (!CheckNotShowInResult(item2.ItemId, activityId))
			{
				RewardItemData item = new RewardItemData(item2.ItemId, item2.Count);
				list.Add(item);
			}
		}
		return list;
	}

	private bool CheckNotShowInResult(int itemId, int activityId)
	{
		int expItemId = GetExpItemId(activityId);
		int pointsItemId = GetPointsItemId(activityId);
		if (itemId != expItemId)
		{
			return itemId == pointsItemId;
		}
		return true;
	}

	public bool GetPermanentIsDifficultCompleted(int mapId, int difficult)
	{
		Dictionary<int, List<int>> dictionary = GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(mapId);
		if (dictionary == null || !dictionary.TryGetValue(difficult, out var value))
		{
			return false;
		}
		foreach (int item in value)
		{
			if (GetPermanentChallengeStateById(item) != EChallengeState.Finish)
			{
				return false;
			}
		}
		return true;
	}

	public (int ChallengeId, int MarkId)? GetPermanentDefaultChallengeIdAndMarkId(int? mapId = null)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (mapId.HasValue)
		{
			return GetDefaultChallengeIdAndMarkIdByMapId(mapId.Value);
		}
		int? num = WorldMapModel.Instance?.WorldMapId;
		if (num.HasValue)
		{
			IReadOnlyList<PhantomBattleMapParam> readOnlyList = PhantomArenaConfig.Instance?.GetPhantomBattleMapParamByMapId(num.Value);
			if (readOnlyList != null)
			{
				foreach (PhantomBattleMapParam item in readOnlyList)
				{
					PhantomBattleMapParam current = item;
					(int, int)? defaultChallengeIdAndMarkIdByMapId = GetDefaultChallengeIdAndMarkIdByMapId(current.Id);
					if (defaultChallengeIdAndMarkIdByMapId.HasValue)
					{
						return defaultChallengeIdAndMarkIdByMapId;
					}
				}
			}
		}
		List<int> list = GetPermanentPhantomArenaActivityData()?.GetAllChallengeIds();
		if (list == null)
		{
			return null;
		}
		(int, int)? result = null;
		foreach (int item2 in list)
		{
			PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(item2);
			result = (item2, phantomBattleChallenge.MarkId);
			EChallengeState permanentChallengeStateById = GetPermanentChallengeStateById(item2);
			if (permanentChallengeStateById == EChallengeState.Pending || permanentChallengeStateById == EChallengeState.Lock)
			{
				return result;
			}
		}
		return result;
	}

	private (int ChallengeId, int MarkId)? GetDefaultChallengeIdAndMarkIdByMapId(int mapId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		(int, int)? result = null;
		IReadOnlyList<PhantomBattleChallenge> readOnlyList = PhantomArenaConfig.Instance?.GetPhantomBattleChallengeByMapId(mapId);
		if (readOnlyList == null)
		{
			return null;
		}
		foreach (PhantomBattleChallenge item in readOnlyList)
		{
			PhantomBattleChallenge current = item;
			int markId = current.MarkId;
			result = (current.Id, markId);
			EChallengeState permanentChallengeStateById = GetPermanentChallengeStateById(current.Id);
			if (permanentChallengeStateById == EChallengeState.Lock || permanentChallengeStateById == EChallengeState.Pending)
			{
				break;
			}
		}
		return result;
	}

	public List<int>? GetPermanentSortedDifficultList(int mapId)
	{
		Dictionary<int, List<int>> dictionary = GetPermanentPhantomArenaActivityData()?.GetDifficultChallengeIdsMap(mapId);
		if (dictionary == null)
		{
			return null;
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort((int a, int b) => a - b);
		return list;
	}

	public List<UiDynamicTab> GetCollectTabDataList(EUiViewName viewName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(viewName);
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		foreach (UiDynamicTab item in (IEnumerable<UiDynamicTab>)viewTabList)
		{
			UiDynamicTab current = item;
			if (FunctionModel.Instance.IsOpen(current.FunctionId))
			{
				list.Add(current);
			}
		}
		return list;
	}

	public DetailViewCardItemData GetDetailViewCardData(int cardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		bool flag = IsCardUnlock(cardId);
		bool outlookUnlocked = IsCardOutlookUnlock(cardId);
		Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
		int value;
		int value2;
		return new DetailViewCardItemData
		{
			IsLock = !flag,
			CardId = cardId,
			Cost = phantomBattleCardConfig.Cost,
			Attack = (dictionary.TryGetValue(0, out value) ? value : 0),
			Life = (dictionary.TryGetValue(1, out value2) ? value2 : 0),
			Element = phantomBattleCardConfig.Element,
			CardFaceType = GetCardFaceType(cardId),
			CardFaceTexturePath = phantomBattleCardConfig.CardFaceTexture,
			CardSpineData = CreateCardSpineData(cardId),
			OutlookUnlocked = outlookUnlocked,
			CardType = (ECardType)phantomBattleCardConfig.Type
		};
	}

	public List<CollectGridCardData> GetCollectCardDataListByIdList(List<int> cardIdList)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<CollectGridCardData> list = new List<CollectGridCardData>();
		foreach (int cardId in cardIdList)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
			Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
			bool outlookUnlocked = IsCardOutlookUnlock(cardId);
			CollectGridCardData item = new CollectGridCardData
			{
				CardId = cardId,
				CardFaceTexturePath = phantomBattleCardConfig.CardFaceTexture,
				Cost = phantomBattleCardConfig.Cost,
				Element = phantomBattleCardConfig.Element,
				Attack = (dictionary.TryGetValue(0, out var value) ? value : 0),
				Life = (dictionary.TryGetValue(1, out var value2) ? value2 : 0),
				IsLocked = !IsCardUnlock(cardId),
				OutlookUnlocked = outlookUnlocked,
				CardFaceType = GetCardFaceType(cardId),
				CardSpineData = CreateCardSpineData(cardId),
				CardType = (ECardType)phantomBattleCardConfig.Type
			};
			list.Add(item);
		}
		return list;
	}

	public List<CollectGridCardData> GetCollectCardDataList(int activityId, int elementId = -1, bool includeNpcCard = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCard> phantomBattleCardByActivityId = PhantomArenaConfig.Instance.GetPhantomBattleCardByActivityId(activityId);
		List<CollectGridCardData> list = new List<CollectGridCardData>();
		foreach (PhantomBattleCard item2 in phantomBattleCardByActivityId)
		{
			PhantomBattleCard current = item2;
			if (current.ActivityId == activityId && (!current.IsNpcCard || includeNpcCard) && (elementId == -1 || current.Element == elementId))
			{
				int id = current.Id;
				Dictionary<int, int> dictionary = current.InitAttack();
				bool outlookUnlocked = IsCardOutlookUnlock(id);
				CollectGridCardData item = new CollectGridCardData
				{
					CardId = id,
					CardFaceTexturePath = current.CardFaceTexture,
					Cost = current.Cost,
					Element = current.Element,
					Attack = (dictionary.TryGetValue(0, out var value) ? value : 0),
					Life = (dictionary.TryGetValue(1, out var value2) ? value2 : 0),
					IsLocked = !IsCardUnlock(id),
					CardSpineData = CreateCardSpineData(id),
					CardFaceType = GetCardFaceType(id),
					OutlookUnlocked = outlookUnlocked,
					CardType = (ECardType)current.Type
				};
				list.Add(item);
			}
		}
		list.Sort(CardDataSort);
		return list;
	}

	private int ElementCountSortById(CardElementCount configA, CardElementCount configB)
	{
		int elementId = configA.ElementId;
		int elementId2 = configB.ElementId;
		if (elementId == 0 && elementId2 != 0)
		{
			return 1;
		}
		if (elementId2 == 0 && elementId != 0)
		{
			return -1;
		}
		return elementId - elementId2;
	}

	private int CardDataSort(CollectGridCardData dataA, CollectGridCardData dataB)
	{
		int element = dataA.Element;
		int element2 = dataB.Element;
		if (element == 0 && element2 != 0)
		{
			return 1;
		}
		if (element2 == 0 && element != 0)
		{
			return -1;
		}
		if (element == element2)
		{
			return dataB.Cost - dataA.Cost;
		}
		return element - element2;
	}

	public Dictionary<int, int[]> GetCollectCardElementCount(int activityId)
	{
		List<CollectGridCardData> collectCardDataList = GetCollectCardDataList(activityId);
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (CollectGridCardData item in collectCardDataList)
		{
			if (!dictionary.TryGetValue(item.Element, out var value))
			{
				value = new int[2];
			}
			int num = (IsCardUnlock(item.CardId) ? 1 : 0);
			dictionary[item.Element] = new int[2]
			{
				value[0] + num,
				value[1] + 1
			};
		}
		return dictionary;
	}

	public List<CardElementCount> GetCollectCardElementDataList(int activityId)
	{
		Dictionary<int, int[]> collectCardElementCount = GetCollectCardElementCount(activityId);
		List<CardElementCount> list = new List<CardElementCount>();
		bool flag = IsNewPhantomArenaActivity(activityId);
		CardElementCount cardElementCount = null;
		if (flag)
		{
			cardElementCount = new CardElementCount
			{
				ElementId = -1,
				Count = 0,
				All = 0
			};
		}
		foreach (KeyValuePair<int, int[]> item2 in collectCardElementCount)
		{
			if (item2.Key != 0 || flag)
			{
				CardElementCount item = new CardElementCount
				{
					ElementId = item2.Key,
					Count = item2.Value[0],
					All = item2.Value[1]
				};
				list.Add(item);
				if (cardElementCount != null)
				{
					cardElementCount.Count += item2.Value[0];
					cardElementCount.All += item2.Value[1];
				}
			}
		}
		list.Sort(ElementCountSortById);
		if (cardElementCount != null)
		{
			list.Insert(0, cardElementCount);
		}
		return list;
	}

	private int BadgeSortById(int badgeIdA, int badgeIdB)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(badgeIdA);
		PhantomBattleBadge phantomBattleBadgeById2 = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(badgeIdB);
		return phantomBattleBadgeById.SortIndex - phantomBattleBadgeById2.SortIndex;
	}

	public List<int> GetCollectBadgeIdList(int activityId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadge> allPhantomBattleBadge = PhantomArenaConfig.Instance.GetAllPhantomBattleBadge();
		List<int> list = new List<int>();
		foreach (PhantomBattleBadge item in allPhantomBattleBadge)
		{
			PhantomBattleBadge current = item;
			if (current.ActivityId == activityId)
			{
				int id = current.Id;
				list.Add(id);
			}
		}
		return list;
	}

	public Dictionary<int, List<int>> GetCollectBadgeGroupMap(int activityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<int> collectBadgeIdList = GetCollectBadgeIdList(activityId);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (int item in collectBadgeIdList)
		{
			PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(item);
			int groupId = phantomBattleBadgeById.GroupId;
			if (!dictionary.TryGetValue(groupId, out var value))
			{
				value = (dictionary[groupId] = new List<int>());
			}
			value.Add(item);
		}
		foreach (List<int> value2 in dictionary.Values)
		{
			value2.Sort(BadgeSortById);
		}
		return dictionary;
	}

	public List<CollectBadgeGroupData> GetCollectBadgeGroupDataList(int activityId)
	{
		Dictionary<int, List<int>> collectBadgeGroupMap = GetCollectBadgeGroupMap(activityId);
		List<CollectBadgeGroupData> list = new List<CollectBadgeGroupData>();
		foreach (KeyValuePair<int, List<int>> item2 in collectBadgeGroupMap)
		{
			CollectBadgeGroupData item = new CollectBadgeGroupData
			{
				GroupId = item2.Key,
				BadgeIdList = item2.Value
			};
			list.Add(item);
		}
		return list;
	}

	public int GetCardUnlockCount(int activityId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCard> phantomBattleCardByActivityId = PhantomArenaConfig.Instance.GetPhantomBattleCardByActivityId(activityId);
		int num = 0;
		foreach (PhantomBattleCard item in phantomBattleCardByActivityId)
		{
			PhantomBattleCard current = item;
			if (current.ActivityId == activityId && !current.IsNpcCard && IsCardUnlock(current.Id))
			{
				num++;
			}
		}
		return num;
	}

	public int GetCardAllCount(int activityId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCard> phantomBattleCardByActivityId = PhantomArenaConfig.Instance.GetPhantomBattleCardByActivityId(activityId);
		int num = 0;
		foreach (PhantomBattleCard item in phantomBattleCardByActivityId)
		{
			PhantomBattleCard current = item;
			if (current.ActivityId == activityId && !current.IsNpcCard)
			{
				num++;
			}
		}
		return num;
	}

	public int GetBadgeUnlockCount(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadge> allPhantomBattleBadge = PhantomArenaConfig.Instance.GetAllPhantomBattleBadge();
		int num = 0;
		foreach (PhantomBattleBadge item in allPhantomBattleBadge)
		{
			PhantomBattleBadge current = item;
			if (IsBadgeUnlock(current.Id) && current.ActivityId == activityId)
			{
				num++;
			}
		}
		return num;
	}

	public int GetBadgeAllCount(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadge> allPhantomBattleBadge = PhantomArenaConfig.Instance.GetAllPhantomBattleBadge();
		int num = 0;
		foreach (PhantomBattleBadge item in allPhantomBattleBadge)
		{
			PhantomBattleBadge current = item;
			if (current.ActivityId == activityId)
			{
				num++;
			}
		}
		return num;
	}

	public ECollectRewardState GetCardRewardStateById(int rewardId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRewardInfo cardRewardInfoById = GetCardRewardInfoById(rewardId);
		PhantomBattleCardReward phantomBattleCardRewardById = PhantomArenaConfig.Instance.GetPhantomBattleCardRewardById(rewardId);
		int activityId = phantomBattleCardRewardById.ActivityId;
		if (cardRewardInfoById != null && GetCardUnlockCount(activityId) >= cardRewardInfoById.UnlockNum)
		{
			if (!cardRewardInfoById.IsRewarded)
			{
				return ECollectRewardState.Finish;
			}
			return ECollectRewardState.Taken;
		}
		return ECollectRewardState.Pending;
	}

	public int GetCardRewardNeedCountById(int rewardId)
	{
		return GetCardRewardInfoById(rewardId).UnlockNum;
	}

	public float GetCardRewardProgress(int activityId)
	{
		List<int> cardRewardConfigList = GetCardRewardConfigList(activityId);
		List<int> list = new List<int>();
		foreach (int item in cardRewardConfigList)
		{
			int cardRewardNeedCountById = GetCardRewardNeedCountById(item);
			list.Add(cardRewardNeedCountById);
		}
		int cardUnlockCount = GetCardUnlockCount(activityId);
		return CalculateProgressByNumberList(list, cardUnlockCount);
	}

	public List<RewardTuple> GetCardRewardPopupTupleData(int rewardId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		List<RewardTuple> list = new List<RewardTuple>();
		PhantomBattleCardReward phantomBattleCardRewardById = PhantomArenaConfig.Instance.GetPhantomBattleCardRewardById(rewardId);
		int dropId = phantomBattleCardRewardById.DropId;
		DropPackage value = RewardConfig.Instance.GetDropPackage(dropId).Value;
		Dictionary<int, int> dictionary = value.DropPreview();
		bool isRewarded = GetCardRewardInfoById(rewardId).IsRewarded;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			RewardTuple item = new RewardTuple
			{
				Id = item2.Key,
				Num = item2.Value,
				Taken = isRewarded
			};
			list.Add(item);
		}
		return list;
	}

	public int GetBadgeRewardNeedCountById(int rewardId)
	{
		return GetBadgeRewardInfoById(rewardId).UnlockNum;
	}

	public ECollectRewardState GetBadgeRewardStateById(int rewardId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadgeRewardInfo badgeRewardInfoById = GetBadgeRewardInfoById(rewardId);
		PhantomBattleBadgeReward phantomBattleBadgeRewardById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardById(rewardId);
		int activityId = phantomBattleBadgeRewardById.ActivityId;
		if (badgeRewardInfoById != null && GetBadgeUnlockCount(activityId) >= badgeRewardInfoById.UnlockNum)
		{
			if (!badgeRewardInfoById.IsRewarded)
			{
				return ECollectRewardState.Finish;
			}
			return ECollectRewardState.Taken;
		}
		return ECollectRewardState.Pending;
	}

	private float CalculateProgressByNumberList(List<int> numberList, int progress)
	{
		float result = 0f;
		if (numberList.Count <= 0 || progress == 0)
		{
			return result;
		}
		int num = 0;
		for (int i = 0; i < numberList.Count; i++)
		{
			int num2 = numberList[i];
			if (progress < num2)
			{
				break;
			}
			num = i + 1;
		}
		if (num >= numberList.Count)
		{
			return 1f;
		}
		int num3 = numberList[num];
		int num4 = ((num > 0) ? numberList[num - 1] : 0);
		return 1f / (float)numberList.Count * ((float)num + (float)(progress - num4) / (float)(num3 - num4));
	}

	public float GetBadgeRewardProgress(int activityId)
	{
		List<int> badgeRewardConfigList = GetBadgeRewardConfigList(activityId);
		List<int> list = new List<int>();
		foreach (int item in badgeRewardConfigList)
		{
			int badgeRewardNeedCountById = GetBadgeRewardNeedCountById(item);
			list.Add(badgeRewardNeedCountById);
		}
		int badgeUnlockCount = GetBadgeUnlockCount(activityId);
		return CalculateProgressByNumberList(list, badgeUnlockCount);
	}

	public List<RewardTuple> GetBadgeRewardPopupTupleData(int rewardId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		List<RewardTuple> list = new List<RewardTuple>();
		PhantomBattleBadgeReward phantomBattleBadgeRewardById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardById(rewardId);
		int dropId = phantomBattleBadgeRewardById.DropId;
		DropPackage value = RewardConfig.Instance.GetDropPackage(dropId).Value;
		Dictionary<int, int> dictionary = value.DropPreview();
		bool isRewarded = GetBadgeRewardInfoById(rewardId).IsRewarded;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			RewardTuple item = new RewardTuple
			{
				Id = item2.Key,
				Num = item2.Value,
				Taken = isRewarded
			};
			list.Add(item);
		}
		return list;
	}

	public List<CollectCardDetailViewTabData> GetDetailViewTabDataList()
	{
		CollectCardDetailViewTabData item = new CollectCardDetailViewTabData
		{
			Index = ECollectCardDetailViewTab.Detail,
			NameId = "PhantomBattle_1013"
		};
		CollectCardDetailViewTabData item2 = new CollectCardDetailViewTabData
		{
			Index = ECollectCardDetailViewTab.Outlook,
			NameId = "PhantomBattle_1014"
		};
		return new List<CollectCardDetailViewTabData> { item, item2 };
	}

	public CardDetailItemData GetDetailViewDetailItemData(int cardId, DeckInfo? deckInfo = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		if (phantomBattleCardConfig.Type == 3)
		{
			return GetFieldCardDetailItemData(phantomBattleCardConfig, deckInfo);
		}
		return GetNormalCardDetailItemData(phantomBattleCardConfig);
	}

	private ICardDetailActiveSkillData? GetActiveSkillData(PhantomBattleCard config)
	{
		if (config.DurableSkillId > 0)
		{
			return new CardDetailActiveSkillData
			{
				Desc = config.DurableSkillDescription,
				Params = new List<string>(config.DurableSkillDescriptionParams())
			};
		}
		return null;
	}

	public CardDetailItemData GetFieldCardDetailItemData(PhantomBattleCard config, DeckInfo? deckInfo = null)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		bool num = deckInfo?.GetFieldCardSlot()?.CardId == config.Id;
		int num2 = (num ? (deckInfo?.GetFieldCardConditionCurNum() ?? 0) : 0);
		int num3 = (num ? (deckInfo?.GetFieldCardConditionTargetNum() ?? 0) : 0);
		string conditionDesc = ((num2 >= num3 && num3 != 0) ? config.FieldConditionDesc : config.FieldUnlockConditionDesc);
		ICardDetailConditionOutData outData = new CardDetailConditionOutData
		{
			CurrentProgress = num2,
			MaxProgress = num3,
			Icon = config.FieldConditionIcon,
			ConditionDesc = conditionDesc
		};
		int totalEffectCount = (config.InitAttack().TryGetValue(14, out var value) ? value : 0);
		ICardDetailEffectCountData effectCountData = ((config.CountSkill > 0) ? new CardDetailEffectCountData
		{
			CurrentEffectCount = 0,
			TotalEffectCount = totalEffectCount
		} : null);
		ICardDetailPassiveSkillData passiveSkillData = new CardDetailPassiveSkillData
		{
			Desc = ((config.CountSkill > 0) ? config.CountSkillDescription : config.CardEffectDescription),
			Params = new List<string>((config.CountSkill > 0) ? config.CountSkillDescriptionParams() : config.CardEffectDescriptionParams()),
			FieldData = new CardDetailPassiveSkillFieldData
			{
				OutData = outData
			},
			EffectCountData = effectCountData
		};
		ICardDetailActiveSkillData activeSkillData = GetActiveSkillData(config);
		return new CardDetailItemData
		{
			Name = config.Name,
			ActiveSkillData = ((config.DurableSkillId > 0) ? activeSkillData : null),
			PassiveSkillData = passiveSkillData
		};
	}

	private ICardDetailPassiveSkillData? GetCountSkillData(PhantomBattleCard config)
	{
		if (config.CountSkill > 0)
		{
			int totalEffectCount = (config.InitAttack().TryGetValue(14, out var value) ? value : 0);
			ICardDetailEffectCountData effectCountData = new CardDetailEffectCountData
			{
				CurrentEffectCount = 0,
				TotalEffectCount = totalEffectCount
			};
			return new CardDetailPassiveSkillData
			{
				Desc = config.CountSkillDescription,
				Params = new List<string>(config.CountSkillDescriptionParams()),
				EffectCountData = effectCountData
			};
		}
		return null;
	}

	private ICardDetailDurationData? GetDurationData(PhantomBattleCard config)
	{
		int num = (config.InitAttack().TryGetValue(12, out var value) ? value : 0);
		if (num > 0)
		{
			return new CardDetailDurationData
			{
				DurationDesc = $"{num}/{num}"
			};
		}
		return null;
	}

	public CardDetailItemData GetNormalCardDetailItemData(PhantomBattleCard config)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = config.InitAttack();
		int[] array = config.CardFactorId();
		List<CardDetailFactorDescItemData> list = new List<CardDetailFactorDescItemData>();
		foreach (int item in (IEnumerable<int>)array)
		{
			CardDetailFactorDescItemData cardDetailFactorDescItemData = new CardDetailFactorDescItemData();
			cardDetailFactorDescItemData.FactorConfigId = item;
			cardDetailFactorDescItemData.IsActive = false;
			list.Add(cardDetailFactorDescItemData);
		}
		ICardAttributeData cardAttributeData = new CardAttributeData
		{
			Cost = config.Cost,
			Attack = (dictionary.TryGetValue(0, out var value) ? value : 0),
			Life = (dictionary.TryGetValue(1, out var value2) ? value2 : 0)
		};
		ICardDescriptionData cardDescriptionData = new CardDescriptionData
		{
			Description = config.CardEffectDescription,
			DescriptionParams = new List<string>(config.CardEffectDescriptionParams())
		};
		ICardDetailDurationData durationData = GetDurationData(config);
		ICardDetailActiveSkillData activeSkillData = GetActiveSkillData(config);
		ICardDetailPassiveSkillData countSkillData = GetCountSkillData(config);
		bool flag = config.Type == 2;
		return new CardDetailItemData
		{
			Name = config.Name,
			AttributeData = (flag ? null : cardAttributeData),
			CardDescriptionData = (flag ? null : cardDescriptionData),
			FactorDataList = list,
			DurationData = durationData,
			ActiveSkillData = activeSkillData,
			PassiveSkillData = countSkillData
		};
	}

	public List<int> GetDetailViewEntryData(int cardId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
		list.AddRange(phantomBattleCardConfig.GetEntryIdListBytes());
		foreach (int item in (IEnumerable<int>)phantomBattleCardConfig.CardFactorId())
		{
			PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(item);
			int entryId = phantomBattleFactorConfig.EntryId;
			if (entryId > 0 && !list.Contains(entryId))
			{
				list.Add(entryId);
			}
		}
		return list;
	}

	public void UpdateCardRewardByNotify(PhantomBattleCardRewardInfoUpdateNotify notify)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleCardRewardInfo> phantomBattleCardRewardInfos = (IReadOnlyList<PhantomBattleCardRewardInfo>)notify.PhantomBattleCardRewardInfos;
		PhantomBattleCardReward phantomBattleCardRewardById = PhantomArenaConfig.Instance.GetPhantomBattleCardRewardById(phantomBattleCardRewardInfos[0].PhantomBattleCardRewardId);
		int activityId = phantomBattleCardRewardById.ActivityId;
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		PhantomBattleCardRewardInfo[] array = new PhantomBattleCardRewardInfo[phantomBattleCardRewardInfos.Count];
		for (int i = 0; i < phantomBattleCardRewardInfos.Count; i++)
		{
			array[i] = phantomBattleCardRewardInfos[i];
		}
		phantomArenaActivityData.UpdateCardReward(array);
	}

	public void UpdateCardRewardByIds(List<int> rewardIds)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardReward phantomBattleCardRewardById = PhantomArenaConfig.Instance.GetPhantomBattleCardRewardById(rewardIds[0]);
		int activityId = phantomBattleCardRewardById.ActivityId;
		GetPhantomArenaActivityData(activityId).UpdateCardRewardByIds(rewardIds);
	}

	public void AddBadgeListByNotify(PhantomBattleBadgeInfoUpdateNotify notify)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadgeInfo> phantomBattleBadgeInfos = (IReadOnlyList<PhantomBattleBadgeInfo>)notify.PhantomBattleBadgeInfos;
		PhantomBattleBadge phantomBattleBadgeById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeById(phantomBattleBadgeInfos[0].PhantomBattleBadgeId);
		int activityId = phantomBattleBadgeById.ActivityId;
		PhantomBattleBadgeInfo[] array = new PhantomBattleBadgeInfo[phantomBattleBadgeInfos.Count];
		for (int i = 0; i < phantomBattleBadgeInfos.Count; i++)
		{
			array[i] = phantomBattleBadgeInfos[i];
		}
		GetPhantomArenaActivityData(activityId).AddBadgeListByNotify(array);
	}

	public void UpdateBadgeRewardByNotify(PhantomBattleBadgeRewardInfoUpdateNotify notify)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomBattleBadgeRewardInfo> phantomBattleBadgeRewardInfos = (IReadOnlyList<PhantomBattleBadgeRewardInfo>)notify.PhantomBattleBadgeRewardInfos;
		PhantomBattleBadgeReward phantomBattleBadgeRewardById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardById(phantomBattleBadgeRewardInfos[0].PhantomBattleBadgeRewardId);
		int activityId = phantomBattleBadgeRewardById.ActivityId;
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		PhantomBattleBadgeRewardInfo[] array = new PhantomBattleBadgeRewardInfo[phantomBattleBadgeRewardInfos.Count];
		for (int i = 0; i < phantomBattleBadgeRewardInfos.Count; i++)
		{
			array[i] = phantomBattleBadgeRewardInfos[i];
		}
		phantomArenaActivityData.UpdateBadgeReward(array);
	}

	public void UpdateBadgeRewardByIds(List<int> rewardIds)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadgeReward phantomBattleBadgeRewardById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardById(rewardIds[0]);
		int activityId = phantomBattleBadgeRewardById.ActivityId;
		GetPhantomArenaActivityData(activityId).UpdateBadgeRewardByIds(rewardIds);
	}

	public List<int> GetCardRewardConfigList(int activityId)
	{
		return PhantomArenaConfig.Instance.GetPhantomBattleCardRewardIdList(activityId);
	}

	public List<int> GetBadgeRewardConfigList(int activityId)
	{
		return PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardIdList(activityId);
	}

	public PhantomBattleCardRewardInfo GetCardRewardInfoById(int rewardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardReward phantomBattleCardRewardById = PhantomArenaConfig.Instance.GetPhantomBattleCardRewardById(rewardId);
		int activityId = phantomBattleCardRewardById.ActivityId;
		return GetPhantomArenaActivityData(activityId).GetCardRewardInfoById(rewardId);
	}

	public PhantomBattleBadgeRewardInfo GetBadgeRewardInfoById(int rewardId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadgeReward phantomBattleBadgeRewardById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeRewardById(rewardId);
		int activityId = phantomBattleBadgeRewardById.ActivityId;
		return GetPhantomArenaActivityData(activityId).GetBadgeRewardInfoById(rewardId);
	}

	public List<BadgeGroupSkillData> GetBadgeSkillByGroupId(int groupId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadgeGroup phantomBattleBadgeGroupById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeGroupById(groupId);
		Span<int> phantomBattleSkillIdBytes = phantomBattleBadgeGroupById.GetPhantomBattleSkillIdBytes();
		List<BadgeGroupSkillData> list = new List<BadgeGroupSkillData>();
		Span<int> span = phantomBattleSkillIdBytes;
		for (int i = 0; i < span.Length; i++)
		{
			int skillId = span[i];
			BadgeGroupSkillData item = new BadgeGroupSkillData
			{
				GroupId = groupId,
				SkillId = skillId
			};
			list.Add(item);
		}
		return list;
	}

	public BadgeGroupCollectCountData GetBadgeCollectCountByGroupId(int groupId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleBadgeGroup phantomBattleBadgeGroupById = PhantomArenaConfig.Instance.GetPhantomBattleBadgeGroupById(groupId);
		int activityId = phantomBattleBadgeGroupById.ActivityId;
		if (!GetCollectBadgeGroupMap(activityId).TryGetValue(groupId, out List<int> value))
		{
			value = new List<int>();
		}
		PhantomBattleBadgeGroup phantomBattleBadgeGroupById2 = PhantomArenaConfig.Instance.GetPhantomBattleBadgeGroupById(groupId);
		int num = 0;
		foreach (int item in value)
		{
			if (IsBadgeUnlock(item))
			{
				num++;
			}
		}
		return new BadgeGroupCollectCountData
		{
			Now = num,
			Need = phantomBattleBadgeGroupById2.Num,
			All = value.Count
		};
	}

	public void UpdateTaskInfo(PhantomBattleTaskInfoNotify notify)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActivityTask> activityTasks = (IReadOnlyList<ActivityTask>)notify.ActivityTasks;
		PhantomBattleTask value = PhantomArenaConfig.Instance.GetTaskConfigById(activityTasks[0].Id).Value;
		int activityId = value.ActivityId;
		ActivityTask[] array = new ActivityTask[activityTasks.Count];
		for (int i = 0; i < activityTasks.Count; i++)
		{
			array[i] = activityTasks[i];
		}
		GetPhantomArenaActivityData(activityId).UpdateTaskInfo(array);
	}

	public void UpdateTaskByIds(List<int> taskIds)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleTask value = PhantomArenaConfig.Instance.GetTaskConfigById(taskIds[0]).Value;
		int activityId = value.ActivityId;
		GetPhantomArenaActivityData(activityId).UpdateTaskByIdList(taskIds);
	}

	public List<int> GetTaskTabList(int activityId)
	{
		Dictionary<int, List<int>> taskTabMap = GetPhantomArenaActivityData(activityId).GetTaskTabMap();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<int>> item in taskTabMap)
		{
			if (item.Value.Count > 0)
			{
				list.Add(item.Key);
			}
		}
		list.Sort((int a, int b) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleTaskTab value = PhantomArenaConfig.Instance.GetTaskTabConfigById(a).Value;
			PhantomBattleTaskTab value2 = PhantomArenaConfig.Instance.GetTaskTabConfigById(b).Value;
			return value2.Order - value.Order;
		});
		return list;
	}

	public List<PhantomArenaTaskData> GetTaskDataByTabId(int tabId, int activityId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<int>> taskTabMap = GetPhantomArenaActivityData(activityId).GetTaskTabMap();
		Dictionary<int, ActivityTask> taskMap = GetPhantomArenaActivityData(activityId).GetTaskMap();
		if (!taskTabMap.TryGetValue(tabId, out List<int> value))
		{
			return new List<PhantomArenaTaskData>();
		}
		List<PhantomArenaTaskData> list = new List<PhantomArenaTaskData>();
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		int shopItemId = phantomBattleActivityConfig.ShopItemId;
		foreach (int item3 in value)
		{
			Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(item3);
			PhantomBattleTask value2 = taskConfigById.Value;
			int normalDropId = value2.NormalDropId;
			List<TItem> previewReward = GetPhantomArenaActivityData(activityId).GetPreviewReward(normalDropId);
			if (IsInLimitTime(activityId).Item1)
			{
				bool flag = false;
				for (int i = 0; i <= previewReward.Count; i++)
				{
					TItem tItem = previewReward[i];
					if (tItem.ItemData.ItemId == shopItemId)
					{
						flag = true;
						ref int count = ref tItem.Count;
						int num = count;
						value2 = taskConfigById.Value;
						count = num + value2.LimitShopItemNum;
					}
				}
				if (!flag)
				{
					InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(shopItemId, 0);
					value2 = taskConfigById.Value;
					TItem item = new TItem(itemData, value2.LimitShopItemNum);
					previewReward.Insert(0, item);
				}
			}
			PhantomArenaTaskData item2 = new PhantomArenaTaskData
			{
				TaskConfig = taskMap[item3],
				Reward = previewReward
			};
			list.Add(item2);
		}
		return list;
	}

	public ActivityTask? GetSpecialTask(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetSpecialTask();
	}

	public List<int> GetAllCanReceiveTaskIdsByTabId(int activityId, int tabId)
	{
		return GetPhantomArenaActivityData(activityId).GetAllCanReceiveTaskIdsByTabId(tabId);
	}

	public (int Current, int Target) GetAllTaskProgress(int activityId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		Dictionary<int, ActivityTask> taskMap = GetPhantomArenaActivityData(activityId).GetTaskMap();
		(int, int) result = (0, taskMap.Count);
		foreach (ActivityTask value in taskMap.Values)
		{
			if ((int)value.Status >= 1)
			{
				result.Item1++;
			}
		}
		return result;
	}

	public int GetAllTaskSecondCurrencyNum(int activityId)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, ActivityTask> taskMap = GetPhantomArenaActivityData(activityId).GetTaskMap();
		int? num = GachaConfig.Instance?.SecondCurrency();
		int num2 = 0;
		foreach (int key in taskMap.Keys)
		{
			Nullable val = PhantomArenaConfig.Instance?.GetTaskConfigById(key);
			int? num3;
			if (!val.HasValue)
			{
				num3 = null;
			}
			else
			{
				PhantomBattleTask valueOrDefault = val.GetValueOrDefault();
				num3 = valueOrDefault.NormalDropId;
			}
			int? num4 = num3;
			if (!num4.HasValue)
			{
				continue;
			}
			RewardConfig instance = RewardConfig.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				Nullable dropPackage = instance.GetDropPackage(num4.Value);
				if (!dropPackage.HasValue)
				{
					obj = null;
				}
				else
				{
					DropPackage valueOrDefault2 = dropPackage.GetValueOrDefault();
					obj = valueOrDefault2.DropPreview();
				}
			}
			Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
			if (dictionary == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				if (item.Key == num)
				{
					num2 += item.Value;
					break;
				}
			}
		}
		return num2;
	}

	public bool GetCacheShopOpen(string shopData)
	{
		ServerStorageUtil.OverrideLocalStringToServerString(ELocalStoragePlayerKey.PhantomArenaEntranceShopRefresh, (EClientStorageSystemIdType)84);
		string text = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)84) as ServerStorageString).Get() ?? "";
		if (shopData.Length < text.Length)
		{
			SetCacheShopOpen(shopData);
			return true;
		}
		return text == shopData;
	}

	public void SetCacheShopOpen(string shopData)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)84) as ServerStorageString).Set(shopData);
	}

	public int GetCurrencyId(int activityId)
	{
		return GetPhantomArenaActivityData(activityId).GetCurrencyId();
	}

	public List<object> GetShopList(int activityId)
	{
		int shopId = GetPhantomArenaActivityData(activityId).GetShopId();
		if (shopId == 0)
		{
			return new List<object>();
		}
		return new List<object>(PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId));
	}

	public void OnShopViewOpen(int activityId)
	{
		int shopId = GetPhantomArenaActivityData(activityId).GetShopId();
		if (shopId != 0)
		{
			List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId);
			List<int> curUnlockShopData = GetCurUnlockShopData(payShopTabData);
			SetCacheShopOpen(string.Join(",", curUnlockShopData));
			EventSystem.Instance.Emit(EEventName.OnPhantomArenaShopOpen);
		}
	}

	public (bool, string) IsInLimitTime(int activityId, string? textId = null)
	{
		return GetPhantomArenaActivityData(activityId).GetIsInLimitTime(textId);
	}

	public bool IsRoleUnlock(int roleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
		int activityId = phantomBattleCardRole.ActivityId;
		return GetPhantomArenaActivityData(activityId).IsRoleUnlock(roleId);
	}

	public bool IsRoleReward(int roleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
		int activityId = phantomBattleCardRole.ActivityId;
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		Span<int> mainRoleListBytes = phantomBattleActivityConfig.GetMainRoleListBytes();
		if (mainRoleListBytes.Contains(roleId))
		{
			Span<int> span = mainRoleListBytes;
			for (int i = 0; i < span.Length; i++)
			{
				int roleId2 = span[i];
				if (GetPhantomArenaActivityData(activityId).IsRoleReward(roleId2))
				{
					return true;
				}
			}
		}
		return GetPhantomArenaActivityData(activityId).IsRoleReward(roleId);
	}

	public bool IsMainRole(int roleId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(roleId);
		int activityId = phantomBattleCardRole.ActivityId;
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(activityId);
		return phantomBattleActivityConfig.GetMainRoleListBytes().Contains(roleId);
	}

	public List<int> GetCardRoleList(int activityId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<PhantomBattleCardRole> phantomBattleCardRoleByActivityId = PhantomArenaConfig.Instance.GetPhantomBattleCardRoleByActivityId(activityId);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		foreach (PhantomBattleCardRole item in phantomBattleCardRoleByActivityId)
		{
			PhantomBattleCardRole current = item;
			if (!current.IsTrail && (current.Type == 0 || (current.Type == 2 && playerGender == EPlayerGender.Female) || (current.Type == 1 && playerGender == EPlayerGender.Male)))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public List<PhantomCardData> CreateCardDataList(IReadOnlyList<PhantomBattleHandCardInfo> dataInfoList)
	{
		List<PhantomCardData> list = new List<PhantomCardData>();
		foreach (PhantomBattleHandCardInfo dataInfo in dataInfoList)
		{
			PhantomCardData phantomCardData = new PhantomCardData();
			phantomCardData.InitData(dataInfo);
			list.Add(phantomCardData);
		}
		return list;
	}

	public bool GetPhantomArenaActivityRedDot(int activityId)
	{
		if (!GetMasterLevelRewardRedDot(activityId) && !CheckTaskRedDot(activityId) && !CheckShopRedDot(activityId) && !GetRoleRewardRedDot(activityId) && !GetCardRewardRedDot(activityId) && !GetBadgeRewardRedDot(activityId))
		{
			return GetGymRedDot(activityId);
		}
		return true;
	}

	public bool GetPermanentPhantomArenaActivityRedDot(int activityId)
	{
		if (!CheckTaskRedDot(activityId) && !GetRoleRewardRedDot(activityId))
		{
			return GetCardRewardRedDot(activityId);
		}
		return true;
	}

	public bool GetChallengeUnlockRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		List<int> list = GetPermanentPhantomArenaActivityData()?.GetAllChallengeIds();
		if (list == null)
		{
			return false;
		}
		foreach (int item in list)
		{
			if (GetChallengeUnlockRedDotById(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetChallengeUnlockRedDotById(int challengeId)
	{
		if (GetPermanentChallengeStateById(challengeId) == EChallengeState.Lock)
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.PhantomArenaChallengeUnlockRedDotCheck, (EClientStorageSystemIdType)92);
		return !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)92) as ServerStorageSet).Has(challengeId);
	}

	public bool GetMapUnlockRedDot()
	{
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.PhantomArenaMapUnlockRedDotCheck, (EClientStorageSystemIdType)93);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)93) as ServerStorageSet).Size() > 0;
	}

	public bool GetMapUnlockRedDotById(int mapId)
	{
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.PhantomArenaMapUnlockRedDotCheck, (EClientStorageSystemIdType)93);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)93) as ServerStorageSet).Has(mapId);
	}

	public void SaveChallengeUnlockRedDotById(int challengeId, bool isUnlock)
	{
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.PhantomArenaChallengeUnlockRedDotCheck, (EClientStorageSystemIdType)92);
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)92) as ServerStorageSet;
		if (isUnlock)
		{
			serverStorageSet.Add(challengeId);
		}
		else
		{
			serverStorageSet.Remove(challengeId);
		}
	}

	public void SaveMapUnlockRedDotById(int mapId, bool isUnlock)
	{
		if (mapId == 1)
		{
			return;
		}
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.PhantomArenaMapUnlockRedDotCheck, (EClientStorageSystemIdType)93);
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)93) as ServerStorageSet;
		if (isUnlock)
		{
			if (!serverStorageSet.Has(mapId))
			{
				serverStorageSet.Add(mapId);
				EventSystem.Instance.Emit(EEventName.OnPhantomArenaMapUnlockUpdate, mapId);
			}
		}
		else if (serverStorageSet.Has(mapId))
		{
			serverStorageSet.Remove(mapId);
			EventSystem.Instance.Emit(EEventName.OnPhantomArenaMapUnlockUpdate, mapId);
		}
	}

	private void RefreshPhantomArenaActivityRedDot(int activityId)
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	public bool GetPhantomArenaButtonRedDot(int activityId)
	{
		RefreshPhantomArenaActivityRedDot(activityId);
		if (!GetRoleRewardRedDot(activityId) && !GetCardRewardRedDot(activityId) && !GetBadgeRewardRedDot(activityId))
		{
			return GetGymRedDot(activityId);
		}
		return true;
	}

	public bool GetGymRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		foreach (int phantomBattleGymLevel in GetPhantomBattleGymLevelList(activityId))
		{
			if (GetGymRedDotById(phantomBattleGymLevel, activityId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetGymRedDotById(int gymLevel, int activityId)
	{
		if (IsGymLock(gymLevel, activityId))
		{
			return false;
		}
		MigrateLocalGymState(ELocalStoragePlayerKey.PhantomArenaEntranceGymRedDotCheck, 3);
		return !IsGymCheckedInActivityCache(gymLevel, activityId, 3);
	}

	public void SetGymRedDotChecked(int gymLevel, int activityId)
	{
		MigrateLocalGymState(ELocalStoragePlayerKey.PhantomArenaEntranceGymRedDotCheck, 3);
		SetGymCheckedInActivityCache(gymLevel, activityId, 3);
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaChallengeUpdate);
	}

	public bool GetRoleRewardRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		foreach (int cardRole in Instance.GetCardRoleList(activityId))
		{
			bool flag = GetPhantomArenaActivityData(activityId).IsRoleUnlock(cardRole);
			bool flag2 = GetPhantomArenaActivityData(activityId).IsRoleReward(cardRole);
			if (flag && !flag2)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetMasterLevelRewardRedDot(int activityId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!GetActivityUnlock(activityId) || GetMasterExpNow(activityId) == 0)
		{
			return false;
		}
		foreach (PhantomBattleMasterLevel phantomBattleMasterLevelConfig in GetPhantomBattleMasterLevelConfigList(activityId))
		{
			PhantomBattleMasterLevel current = phantomBattleMasterLevelConfig;
			int level = current.Level;
			if (GetMasterLevelRewardCanTake(level, activityId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckTaskRedDot(int activityId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		if (phantomArenaActivityData == null)
		{
			return false;
		}
		if (!IsInLimitTime(activityId).Item1 && phantomArenaActivityData.TimeType != EActivityTimeType.Permanent)
		{
			return false;
		}
		Dictionary<int, ActivityTask> taskMap = GetPhantomArenaActivityData(activityId).GetTaskMap();
		foreach (KeyValuePair<int, List<int>> item in GetPhantomArenaActivityData(activityId).GetTaskTabMap())
		{
			foreach (int item2 in item.Value)
			{
				ActivityTask val = (taskMap.TryGetValue(item2, out var value) ? value : null);
				if (val != null && (int)val.Status == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckTaskRedDotByTab(int tabId, int activityId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		Dictionary<int, ActivityTask> taskMap = GetPhantomArenaActivityData(activityId).GetTaskMap();
		if (!GetPhantomArenaActivityData(activityId).GetTaskTabMap().TryGetValue(tabId, out List<int> value))
		{
			return false;
		}
		foreach (int item in value)
		{
			ActivityTask val = (taskMap.TryGetValue(item, out var value2) ? value2 : null);
			if (val != null && (int)val.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckShopRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		if (!IsInLimitTime(activityId).Item1)
		{
			return false;
		}
		PhantomArenaActivityData phantomArenaActivityData = GetPhantomArenaActivityData(activityId);
		int? num = phantomArenaActivityData?.GetShopId();
		if (!num.HasValue || num == 0)
		{
			return false;
		}
		if (phantomArenaActivityData == null || !phantomArenaActivityData.IsUnLock())
		{
			return false;
		}
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)num.Value);
		List<int> curUnlockShopData = GetCurUnlockShopData(payShopTabData);
		return !GetCacheShopOpen(string.Join(",", curUnlockShopData));
	}

	protected List<int> GetCurUnlockShopData(List<PayShopGoods> shopData)
	{
		List<int> list = new List<int>();
		foreach (PayShopGoods shopDatum in shopData)
		{
			PayShopGoodsData goodsData = shopDatum.GetGoodsData();
			if (goodsData != null && goodsData.GetIfCanBuy() && (goodsData.BuyLimit == 0 || goodsData.BoughtCount < goodsData.BuyLimit))
			{
				list.Add(goodsData.Id);
			}
		}
		return list;
	}

	public bool GetCardRewardRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		List<int> cardRewardConfigList = GetCardRewardConfigList(activityId);
		int cardUnlockCount = GetCardUnlockCount(activityId);
		foreach (int item in cardRewardConfigList)
		{
			PhantomBattleCardRewardInfo cardRewardInfoById = GetPhantomArenaActivityData(activityId).GetCardRewardInfoById(item);
			if (cardRewardInfoById != null && cardUnlockCount >= cardRewardInfoById.UnlockNum && !cardRewardInfoById.IsRewarded)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetBadgeRewardRedDot(int activityId)
	{
		if (!GetActivityUnlock(activityId))
		{
			return false;
		}
		List<int> badgeRewardConfigList = GetBadgeRewardConfigList(activityId);
		int badgeUnlockCount = GetBadgeUnlockCount(activityId);
		foreach (int item in badgeRewardConfigList)
		{
			PhantomBattleBadgeRewardInfo badgeRewardInfoById = GetPhantomArenaActivityData(activityId).GetBadgeRewardInfoById(item);
			if (badgeRewardInfoById != null && badgeUnlockCount >= badgeRewardInfoById.UnlockNum && !badgeRewardInfoById.IsRewarded)
			{
				return true;
			}
		}
		return false;
	}

	public static PhantomArenaModel GetOrCreateInstance()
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
		_Instance = new PhantomArenaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomArenaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
