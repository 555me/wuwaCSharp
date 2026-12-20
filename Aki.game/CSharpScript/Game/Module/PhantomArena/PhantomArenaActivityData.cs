using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaActivityData : ActivityBaseData
{
	private const int OPENTIPKEY = 1;

	[StaticVariableRuleIgnore]
	private static List<ActivityType> hideActivityTypeList = new List<ActivityType> { (ActivityType)70 };

	private readonly Dictionary<int, PhantomBattleChallengeInfo> ChallengeInfoMap = new Dictionary<int, PhantomBattleChallengeInfo>();

	private List<PhantomBattleCardGroupInfo> ProtocolDeckInfoList = new List<PhantomBattleCardGroupInfo>();

	private readonly List<DeckInfo> ClientDeckInfoList = new List<DeckInfo>();

	private readonly Dictionary<int, DeckInfo> ClientDeckInfoMap = new Dictionary<int, DeckInfo>();

	private List<PhantomBattleCardInfo> CardInfoList = new List<PhantomBattleCardInfo>();

	private readonly Dictionary<int, PhantomBattleCardRewardInfo> CardRewardMap = new Dictionary<int, PhantomBattleCardRewardInfo>();

	private readonly Dictionary<int, PhantomBattleBadgeRewardInfo> BadgeRewardMap = new Dictionary<int, PhantomBattleBadgeRewardInfo>();

	private PhantomBattleMasterInfo MasterInfo;

	private readonly Dictionary<int, PhantomBattleCardInfo> CardInfoMap = new Dictionary<int, PhantomBattleCardInfo>();

	private readonly Dictionary<int, PhantomBattleRoleInfo> RoleInfoMap = new Dictionary<int, PhantomBattleRoleInfo>();

	private readonly Dictionary<int, PhantomBattleBadgeInfo> BadgeInfoMap = new Dictionary<int, PhantomBattleBadgeInfo>();

	private int MaxCardCountInDeck;

	private int MaxCoreCardCountInDeck;

	private int MaxFieldCardCountInDeck;

	private int MaxItemCardCountInDeck;

	private int MaxNormalCardCountInDeck;

	private int MaxDeckCount;

	private int MaxDeckElementCount;

	private Dictionary<int, int> CostToMaxCardLimitMap = new Dictionary<int, int>();

	private readonly Dictionary<int, ActivityTask> TaskMap = new Dictionary<int, ActivityTask>();

	private readonly Dictionary<int, List<int>> TaskTab = new Dictionary<int, List<int>>();

	private int CurrencyItem;

	private int ShopId;

	private int ActivityLimitTime;

	private readonly Dictionary<int, Dictionary<int, List<int>>> MapToDifficultChallengeIdsMap = new Dictionary<int, Dictionary<int, List<int>>>();

	private readonly List<int> AllChallengeIds = new List<int>();

	private readonly HashSet<int> CurrentUnlockChallengeIds = new HashSet<int>();

	private readonly HashSet<int> UnlockMapIds = new HashSet<int>();

	private int SpecialTaskId;

	public int RecommendQuestId
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(Id);
			return phantomBattleActivityConfig.RecommendQuestId;
		}
	}

	public string RecommendQuestTips
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(Id);
			return phantomBattleActivityConfig.RecommendQuestTips;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Invalid comparison between Unknown and I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		ProtocolDeckInfoList.Clear();
		ClientDeckInfoList.Clear();
		ClientDeckInfoMap.Clear();
		CardInfoList.Clear();
		ChallengeInfoMap.Clear();
		CardInfoMap.Clear();
		CardRewardMap.Clear();
		BadgeInfoMap.Clear();
		BadgeRewardMap.Clear();
		RoleInfoMap.Clear();
		MapToDifficultChallengeIdsMap.Clear();
		UnlockMapIds.Clear();
		AllChallengeIds.Clear();
		PhantomBattleActivity phantomBattleActivityConfig = PhantomArenaConfig.Instance.GetPhantomBattleActivityConfig(Id);
		MaxCoreCardCountInDeck = phantomBattleActivityConfig.FourCostCardCount;
		MaxFieldCardCountInDeck = phantomBattleActivityConfig.AreaCardCount;
		MaxItemCardCountInDeck = phantomBattleActivityConfig.ItemCardMaxCount;
		MaxNormalCardCountInDeck = phantomBattleActivityConfig.NormalCardCount;
		MaxCardCountInDeck = MaxCoreCardCountInDeck + MaxNormalCardCountInDeck + MaxFieldCardCountInDeck;
		MaxDeckCount = phantomBattleActivityConfig.DeckLimit;
		MaxDeckElementCount = phantomBattleActivityConfig.ElementMax;
		CostToMaxCardLimitMap = phantomBattleActivityConfig.CardMaxLimit();
		CurrencyItem = phantomBattleActivityConfig.ShopItemId;
		ShopId = phantomBattleActivityConfig.ShopId;
		PhantomBattleActivityInfo val = null;
		val = (((int)data.Type != 52) ? data.PhantomBattleRecordActivityInfo : data.PhantomBattleActivityInfo);
		if (val != null)
		{
			if ((int)data.Type == 70)
			{
				SetIfFirstOpen(isFirstOpen: false);
			}
			ActivityLimitTime = (int)((double)MathUtils.Instance.LongToNumber(val.TimeLimitShopEndTime) * TimeUtil.Instance.Millisecond);
			RepeatedField<PhantomBattleChallengeInfo> phantomBattleChallengeInfos = val.PhantomBattleChallengeInfos;
			if (phantomBattleChallengeInfos != null)
			{
				PhantomBattleChallengeInfo[] array = new PhantomBattleChallengeInfo[phantomBattleChallengeInfos.Count];
				phantomBattleChallengeInfos.CopyTo(array, 0);
				UpdateChallengeInfoList(array);
			}
			RepeatedField<PhantomBattleCardInfo> phantomBattleCardInfos = val.PhantomBattleCardInfos;
			if (phantomBattleCardInfos != null)
			{
				PhantomBattleCardInfo[] array2 = new PhantomBattleCardInfo[phantomBattleCardInfos.Count];
				phantomBattleCardInfos.CopyTo(array2, 0);
				UpdateCardList(array2);
			}
			RepeatedField<PhantomBattleCardRewardInfo> phantomBattleCardRewardInfos = val.PhantomBattleCardRewardInfos;
			if (phantomBattleCardInfos != null)
			{
				PhantomBattleCardRewardInfo[] array3 = new PhantomBattleCardRewardInfo[phantomBattleCardRewardInfos.Count];
				phantomBattleCardRewardInfos.CopyTo(array3, 0);
				UpdateCardReward(array3);
			}
			RepeatedField<PhantomBattleBadgeInfo> phantomBattleBadgeInfos = val.PhantomBattleBadgeInfos;
			if (phantomBattleBadgeInfos != null)
			{
				PhantomBattleBadgeInfo[] array4 = new PhantomBattleBadgeInfo[phantomBattleBadgeInfos.Count];
				phantomBattleBadgeInfos.CopyTo(array4, 0);
				UpdateBadgeList(array4);
			}
			RepeatedField<PhantomBattleBadgeRewardInfo> phantomBattleBadgeRewardInfos = val.PhantomBattleBadgeRewardInfos;
			if (phantomBattleCardInfos != null)
			{
				PhantomBattleBadgeRewardInfo[] array5 = new PhantomBattleBadgeRewardInfo[phantomBattleBadgeRewardInfos.Count];
				phantomBattleBadgeRewardInfos.CopyTo(array5, 0);
				UpdateBadgeReward(array5);
			}
			RepeatedField<PhantomBattleCardGroupInfo> phantomBattleCardGroupInfos = val.PhantomBattleCardGroupInfos;
			if (phantomBattleCardGroupInfos != null)
			{
				PhantomBattleCardGroupInfo[] array6 = new PhantomBattleCardGroupInfo[phantomBattleCardGroupInfos.Count];
				phantomBattleCardGroupInfos.CopyTo(array6, 0);
				UpdateProtocolDeckInfoList(array6);
			}
			PhantomBattleMasterInfo phantomBattleMasterInfo = val.PhantomBattleMasterInfo;
			if (phantomBattleMasterInfo != null)
			{
				UpdateMasterInfo(phantomBattleMasterInfo);
			}
			RepeatedField<PhantomBattleRoleInfo> phantomBattleRoleInfos = val.PhantomBattleRoleInfos;
			if (phantomBattleRoleInfos != null)
			{
				PhantomBattleRoleInfo[] array7 = new PhantomBattleRoleInfo[phantomBattleRoleInfos.Count];
				phantomBattleRoleInfos.CopyTo(array7, 0);
				UpdateRoleInfo(array7);
			}
			RepeatedField<ActivityTask> activityTasks = val.ActivityTasks;
			if (activityTasks != null)
			{
				ActivityTask[] array8 = new ActivityTask[activityTasks.Count];
				activityTasks.CopyTo(array8, 0);
				UpdateTaskInfo(array8);
			}
			UpdateShopInfo();
		}
	}

	private void UpdateShopInfo()
	{
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaShopOpen);
	}

	public void UpdateChallengeInfoById(int challengeId, bool isUnLock, bool hasPass, bool isUnCover)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!ChallengeInfoMap.ContainsKey(challengeId))
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)76, "挑战进度更新失败，此挑战未初始化", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)challengeId)));
			return;
		}
		PhantomBattleChallengeInfo val = ChallengeInfoMap[challengeId];
		PhantomBattleChallenge phantomBattleChallenge;
		if ((val.IsUnlock != isUnLock) & isUnLock)
		{
			CurrentUnlockChallengeIds.Add(challengeId);
			HashSet<int> unlockMapIds = UnlockMapIds;
			phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
			unlockMapIds.Add(phantomBattleChallenge.MapId);
		}
		val.IsUnlock = isUnLock;
		val.IsPassRewarded = hasPass;
		val.IsUncover = isUnCover;
		PhantomArenaModel.Instance.SaveChallengeUnlockRedDotById(challengeId, isUnLock);
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		instance.SaveMapUnlockRedDotById(phantomBattleChallenge.MapId, isUnLock);
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaChallengeUpdate);
	}

	public void UpdateChallengeInfoList(PhantomBattleChallengeInfo[] challengeInfoList)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		ChallengeInfoMap.Clear();
		MapToDifficultChallengeIdsMap.Clear();
		AllChallengeIds.Clear();
		foreach (PhantomBattleChallengeInfo val in challengeInfoList)
		{
			int phantomBattleChallengeId = val.PhantomBattleChallengeId;
			ChallengeInfoMap[phantomBattleChallengeId] = val;
			PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(phantomBattleChallengeId);
			if (phantomBattleChallenge.IsShowEntrance)
			{
				if (!MapToDifficultChallengeIdsMap.ContainsKey(phantomBattleChallenge.MapId))
				{
					MapToDifficultChallengeIdsMap[phantomBattleChallenge.MapId] = new Dictionary<int, List<int>>();
				}
				Dictionary<int, List<int>> dictionary = MapToDifficultChallengeIdsMap[phantomBattleChallenge.MapId];
				if (!dictionary.ContainsKey(phantomBattleChallenge.Difficult))
				{
					dictionary[phantomBattleChallenge.Difficult] = new List<int>();
				}
				dictionary[phantomBattleChallenge.Difficult].Add(phantomBattleChallengeId);
				AllChallengeIds.Add(phantomBattleChallengeId);
				PhantomArenaModel.Instance.SaveChallengeUnlockRedDotById(phantomBattleChallengeId, val.IsUnlock);
				PhantomArenaModel.Instance.SaveMapUnlockRedDotById(phantomBattleChallenge.MapId, val.IsUnlock);
				if (val.IsUnlock)
				{
					UnlockMapIds.Add(phantomBattleChallenge.MapId);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaChallengeUpdate);
	}

	public void UpdateChallengeFinishConditions(int challengeId, IEnumerable<int> finishConditions)
	{
		if (!ChallengeInfoMap.ContainsKey(challengeId))
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)88, "挑战进度更新失败，此挑战未初始化", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)challengeId)));
		}
		else
		{
			ChallengeInfoMap[challengeId].FinishConditions.Add(finishConditions);
		}
	}

	public void UpdateProtocolDeckInfoList(PhantomBattleCardGroupInfo[] deckList)
	{
		ProtocolDeckInfoList = new List<PhantomBattleCardGroupInfo>(deckList);
		ClientDeckInfoList.Clear();
		ClientDeckInfoMap.Clear();
		foreach (PhantomBattleCardGroupInfo val in deckList)
		{
			DeckInfo deckInfo = CovertProtocolDeckInfoToClientDeckInfo(val);
			ClientDeckInfoList.Add(deckInfo);
			ClientDeckInfoMap[val.Index] = deckInfo;
		}
	}

	public void AddProtocolDeckInfo(PhantomBattleCardGroupInfo deckInfo)
	{
		ProtocolDeckInfoList.Add(deckInfo);
		DeckInfo deckInfo2 = CovertProtocolDeckInfoToClientDeckInfo(deckInfo);
		ClientDeckInfoList.Add(deckInfo2);
		ClientDeckInfoMap[deckInfo.Index] = deckInfo2;
	}

	public void DeleteProtocolDeckInfo(int deckServerId)
	{
		int num = ProtocolDeckInfoList.FindIndex((PhantomBattleCardGroupInfo info) => info.Index == deckServerId);
		if (num != -1)
		{
			ProtocolDeckInfoList.RemoveAt(num);
		}
		num = ClientDeckInfoList.FindIndex((DeckInfo info) => info.GetDeckServerId() == deckServerId);
		if (num != -1)
		{
			ClientDeckInfoList.RemoveAt(num);
		}
		ClientDeckInfoMap.Remove(deckServerId);
	}

	public void UpdateProtocolDeckInfo(PhantomBattleCardGroupInfo deckInfo)
	{
		int index = deckInfo.Index;
		ProtocolDeckInfoList[index] = deckInfo;
		DeckInfo value = CovertProtocolDeckInfoToClientDeckInfo(deckInfo);
		ClientDeckInfoList[index] = value;
		ClientDeckInfoMap[index] = value;
	}

	public void RemoveProtocolDeckInfo(int deckServerId)
	{
		int num = ProtocolDeckInfoList.FindIndex((PhantomBattleCardGroupInfo deckInfo) => deckInfo.Index == deckServerId);
		if (num != -1)
		{
			ProtocolDeckInfoList.RemoveAt(num);
		}
		int num2 = ClientDeckInfoList.FindIndex((DeckInfo deckInfo) => deckInfo.GetDeckServerId() == deckServerId);
		if (num2 != -1)
		{
			ClientDeckInfoList.RemoveAt(num2);
		}
		ClientDeckInfoMap.Remove(deckServerId);
	}

	public PhantomBattleCardSkillUnlockInfo GetFieldCardSkillUnlockInfo(int cardConfigId)
	{
		foreach (DeckInfo clientDeckInfo in ClientDeckInfoList)
		{
			PhantomBattleCardSkillUnlockInfo? fieldCardSkillUnlockInfo = clientDeckInfo.GetFieldCardSkillUnlockInfo();
			if (fieldCardSkillUnlockInfo != null && fieldCardSkillUnlockInfo.CardId == cardConfigId)
			{
				return clientDeckInfo.GetFieldCardSkillUnlockInfo();
			}
		}
		return null;
	}

	public DeckInfo CovertProtocolDeckInfoToClientDeckInfo(PhantomBattleCardGroupInfo deckInfo)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		DeckInfo deckInfo2 = CreateClientDeckInfo();
		foreach (int equipCardId in deckInfo.EquipCardIds)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(equipCardId);
			AddCardContext context = new AddCardContext
			{
				CardId = equipCardId,
				Cost = phantomBattleCardConfig.Cost,
				Element = phantomBattleCardConfig.Element,
				MaxCount = phantomBattleCardConfig.CardGroupNum,
				AddCount = 1,
				CardType = (ECardType)phantomBattleCardConfig.Type
			};
			if (deckInfo2.AddCard(context) != EAddCardResult.Success)
			{
				Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "服务器同步的卡组数据不合规", default(ReadOnlySpan<(string, object)>));
			}
		}
		deckInfo2.SetDeckServerId(deckInfo.Index);
		deckInfo2.SetDeckName(deckInfo.Name);
		deckInfo2.SetCanUse(deckInfo.CanUse);
		foreach (PhantomBattleCardSkillUnlockInfo skillUnlockInfo in deckInfo.SkillUnlockInfos)
		{
			int cardId = skillUnlockInfo.CardId;
			PhantomBattleCard phantomBattleCardConfig2 = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
			if (phantomBattleCardConfig2.Type == 3)
			{
				deckInfo2.SetFieldCardSkillUnlockInfo(skillUnlockInfo);
				break;
			}
		}
		return deckInfo2;
	}

	public DeckInfo CreateClientDeckInfo()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		DeckInfo deckInfo = new DeckInfo();
		deckInfo.SetNormalCardCountLimit(MaxNormalCardCountInDeck);
		deckInfo.SetCoreCardCountLimit(MaxCoreCardCountInDeck);
		deckInfo.SetFieldCardCountLimit(MaxFieldCardCountInDeck);
		deckInfo.SetItemCardCountLimit(MaxItemCardCountInDeck);
		deckInfo.SetElementCountLimit(MaxDeckElementCount);
		EFunctionType functionId = (((int)Type == 70) ? EFunctionType.PermanentPhantomArenaCoreCardSlot : EFunctionType.PhantomArenaCoreCardSlot);
		deckInfo.SetIsCoreCardSlotLocked(!FunctionModel.Instance.IsOpen(functionId));
		deckInfo.SetCoreCost(PhantomArenaConfig.Instance.GetPhantomArenaCardCoreCost());
		deckInfo.SetCostToMaxCardLimitMap(CostToMaxCardLimitMap);
		return deckInfo;
	}

	public void ClearClientDeckInfoList()
	{
		ClientDeckInfoList.Clear();
	}

	public void AddDebugClientDeckInfo(List<int> cardIdList)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DeckInfo deckInfo = CreateClientDeckInfo();
		foreach (int cardId in cardIdList)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardId);
			AddCardContext context = new AddCardContext
			{
				CardId = cardId,
				Cost = phantomBattleCardConfig.Cost,
				Element = phantomBattleCardConfig.Element,
				MaxCount = phantomBattleCardConfig.CardGroupNum,
				AddCount = 1,
				CardType = (ECardType)phantomBattleCardConfig.Type
			};
			deckInfo.AddCard(context);
		}
		ClientDeckInfoList.Add(deckInfo);
	}

	public void UpdateCardList(PhantomBattleCardInfo[] cardList)
	{
		CardInfoList = new List<PhantomBattleCardInfo>(cardList);
		CardInfoMap.Clear();
		foreach (PhantomBattleCardInfo val in cardList)
		{
			CardInfoMap[val.PhantomBattleCardId] = val;
		}
	}

	public void UpdateBadgeList(PhantomBattleBadgeInfo[] badgeList)
	{
		BadgeInfoMap.Clear();
		foreach (PhantomBattleBadgeInfo val in badgeList)
		{
			BadgeInfoMap[val.PhantomBattleBadgeId] = val;
		}
	}

	public void AddCardListByNotify(PhantomBattleCardInfo[] cardList)
	{
		CardInfoList.AddRange(cardList);
		foreach (PhantomBattleCardInfo val in cardList)
		{
			CardInfoMap[val.PhantomBattleCardId] = val;
		}
		if (cardList.Length != 0)
		{
			int phantomBattleCardId = cardList[0].PhantomBattleCardId;
			EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardUnlock, phantomBattleCardId);
			EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardRewardUpdate, Id);
		}
	}

	public void AddBadgeListByNotify(PhantomBattleBadgeInfo[] badgeList)
	{
		foreach (PhantomBattleBadgeInfo val in badgeList)
		{
			BadgeInfoMap[val.PhantomBattleBadgeId] = val;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaBadgeRewardUpdate);
	}

	public List<PhantomBattleCardInfo> GetCardList()
	{
		return CardInfoList;
	}

	public PhantomBattleCardInfo GetCardInfo(int cardId)
	{
		if (!CardInfoMap.ContainsKey(cardId))
		{
			return null;
		}
		return CardInfoMap[cardId];
	}

	public PhantomBattleBadgeInfo GetBadgeInfo(int badgeId)
	{
		if (!BadgeInfoMap.ContainsKey(badgeId))
		{
			return null;
		}
		return BadgeInfoMap[badgeId];
	}

	public bool IsCardUnlock(int cardId)
	{
		PhantomBattleCardInfo cardInfo = GetCardInfo(cardId);
		if (cardInfo == null)
		{
			return false;
		}
		return cardInfo.IsUnlock;
	}

	public bool IsCardOutlookUnlock(int cardId)
	{
		PhantomBattleCardInfo cardInfo = GetCardInfo(cardId);
		if (cardInfo == null)
		{
			return false;
		}
		return cardInfo.IsUnlockOutLook;
	}

	public bool IsBadgeUnlock(int badgeId)
	{
		PhantomBattleBadgeInfo badgeInfo = GetBadgeInfo(badgeId);
		if (badgeInfo == null)
		{
			return false;
		}
		return badgeInfo.IsUnlock;
	}

	public void OnCardOutlookUnlock(int cardId)
	{
		PhantomBattleCardInfo cardInfo = GetCardInfo(cardId);
		if (cardInfo != null)
		{
			cardInfo.IsUnlockOutLook = true;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardOutlookUnlock, cardId);
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardRewardUpdate, Id);
	}

	public bool IsCardOutLookUnlock(int cardId)
	{
		PhantomBattleCardInfo cardInfo = GetCardInfo(cardId);
		if (cardInfo == null)
		{
			return false;
		}
		return cardInfo.IsUnlockOutLook;
	}

	public int GetMaxCardCountInDeck()
	{
		return MaxCardCountInDeck;
	}

	public int GetMaxCoreCardCountInDeck()
	{
		return MaxCoreCardCountInDeck;
	}

	public int GetMaxNormalCardCountInDeck()
	{
		return MaxNormalCardCountInDeck;
	}

	public List<DeckInfo> GetClientDeckInfoList()
	{
		return ClientDeckInfoList;
	}

	public DeckInfo GetClientDeckInfo(int deckId)
	{
		if (!ClientDeckInfoMap.ContainsKey(deckId))
		{
			return null;
		}
		return ClientDeckInfoMap[deckId];
	}

	public List<DeckInfo> CreateDeckInfoListFromProtocol()
	{
		List<DeckInfo> list = new List<DeckInfo>();
		foreach (PhantomBattleCardGroupInfo protocolDeckInfo in ProtocolDeckInfoList)
		{
			list.Add(CovertProtocolDeckInfoToClientDeckInfo(protocolDeckInfo));
		}
		return list;
	}

	public int GetMaxDeckCount()
	{
		return MaxDeckCount;
	}

	public PhantomBattleChallengeInfo GetChallengeInfoById(int challengeId)
	{
		if (!ChallengeInfoMap.ContainsKey(challengeId))
		{
			return null;
		}
		return ChallengeInfoMap[challengeId];
	}

	public Dictionary<int, List<int>> GetDifficultChallengeIdsMap(int mapId)
	{
		if (!MapToDifficultChallengeIdsMap.ContainsKey(mapId))
		{
			return null;
		}
		return MapToDifficultChallengeIdsMap[mapId];
	}

	public List<int> GetAllChallengeIds()
	{
		return AllChallengeIds;
	}

	public int GetFinishedChallengeCount()
	{
		int num = 0;
		foreach (PhantomBattleChallengeInfo value in ChallengeInfoMap.Values)
		{
			if (value.IsPassRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public (bool, string) GetIsInLimitTime(string textId = null)
	{
		int activityLimitTime = ActivityLimitTime;
		if (TimeUtil.Instance.GetServerTime() > (double)activityLimitTime)
		{
			return (false, "");
		}
		string item = ActivityModel.Instance.GetRemainTimeText(activityLimitTime, textId ?? "{0}") ?? "";
		return (true, item);
	}

	public HashSet<int> GetCurrentUnlockChallengeIds()
	{
		return CurrentUnlockChallengeIds;
	}

	public void UpdateRoleInfo(PhantomBattleRoleInfo[] roleInfos)
	{
		foreach (PhantomBattleRoleInfo val in roleInfos)
		{
			RoleInfoMap[val.PhantomBattleRoleId] = val;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaRoleRewardUpdate, Id);
	}

	public void AddRoleInfo(PhantomBattleRoleInfo roleInfo)
	{
		RoleInfoMap[roleInfo.PhantomBattleRoleId] = roleInfo;
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaRoleRewardUpdate, Id);
	}

	public void OnRoleReward(int roleId)
	{
		if (RoleInfoMap.ContainsKey(roleId))
		{
			RoleInfoMap[roleId].IsRewarded = true;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaRoleRewardUpdate, Id);
	}

	public bool IsRoleUnlock(int roleId)
	{
		if (!RoleInfoMap.ContainsKey(roleId))
		{
			return false;
		}
		PhantomBattleRoleInfo val = RoleInfoMap[roleId];
		if (val != null)
		{
			return val.IsUnlock;
		}
		return false;
	}

	public bool IsRoleReward(int roleId)
	{
		if (!RoleInfoMap.ContainsKey(roleId))
		{
			return false;
		}
		PhantomBattleRoleInfo val = RoleInfoMap[roleId];
		if (val != null)
		{
			return val.IsRewarded;
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		_ = Type;
		if (hideActivityTypeList.Contains(Type))
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetPhantomArenaActivityRedDot(Id);
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)Type != 52)
		{
			return false;
		}
		int masterLevelMax = PhantomArenaModel.Instance.GetMasterLevelMax(Id);
		if (GetMasterLevelRewardTakenIds().Count < masterLevelMax - 1)
		{
			return false;
		}
		foreach (PhantomBattleBadgeRewardInfo value in BadgeRewardMap.Values)
		{
			if (!value.IsRewarded)
			{
				return false;
			}
		}
		return true;
	}

	public void UpdateCardReward(PhantomBattleCardRewardInfo[] rewardList)
	{
		CardRewardMap.Clear();
		foreach (PhantomBattleCardRewardInfo val in rewardList)
		{
			CardRewardMap[val.PhantomBattleCardRewardId] = val;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardRewardUpdate, Id);
	}

	public void UpdateBadgeReward(PhantomBattleBadgeRewardInfo[] rewardList)
	{
		BadgeRewardMap.Clear();
		foreach (PhantomBattleBadgeRewardInfo val in rewardList)
		{
			BadgeRewardMap[val.PhantomBattleBadgeRewardId] = val;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaBadgeRewardUpdate);
	}

	public void UpdateBadgeRewardByIds(List<int> rewardIds)
	{
		foreach (int rewardId in rewardIds)
		{
			if (!BadgeRewardMap.ContainsKey(rewardId))
			{
				return;
			}
			BadgeRewardMap[rewardId].IsRewarded = true;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaBadgeRewardUpdate);
	}

	public PhantomBattleCardRewardInfo GetCardRewardInfoById(int rewardId)
	{
		if (!CardRewardMap.ContainsKey(rewardId))
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)76, "获取卡牌奖励失败，奖励信息未初始化", new ReadOnlySpan<(string, object)>(("奖励ID", (object)rewardId)));
		}
		if (!CardRewardMap.ContainsKey(rewardId))
		{
			return null;
		}
		return CardRewardMap[rewardId];
	}

	public void UpdateCardRewardByIds(List<int> rewardIds)
	{
		foreach (int rewardId in rewardIds)
		{
			if (!CardRewardMap.ContainsKey(rewardId))
			{
				return;
			}
			CardRewardMap[rewardId].IsRewarded = true;
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaCardRewardUpdate, Id);
	}

	public PhantomBattleBadgeRewardInfo GetBadgeRewardInfoById(int rewardId)
	{
		if (!BadgeRewardMap.ContainsKey(rewardId))
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)76, "获取徽章奖励失败，奖励信息未初始化", new ReadOnlySpan<(string, object)>(("奖励ID", (object)rewardId)));
		}
		if (!BadgeRewardMap.ContainsKey(rewardId))
		{
			return null;
		}
		return BadgeRewardMap[rewardId];
	}

	public void UpdateMasterInfo(PhantomBattleMasterInfo masterInfo)
	{
		MasterInfo = masterInfo;
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaMasterInfoUpdate);
	}

	public int GetMasterLevel()
	{
		if (MasterInfo == null)
		{
			return 1;
		}
		return MasterInfo.PhantomBattleMasterLevelId;
	}

	public int GetMasterTitleId()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (MasterInfo == null)
		{
			return 1;
		}
		int phantomBattleMasterLevelId = MasterInfo.PhantomBattleMasterLevelId;
		PhantomBattleMasterLevel value = PhantomArenaConfig.Instance.GetPhantomBattleMasterLevelByLevelAndActivityId(phantomBattleMasterLevelId, Id).Value;
		return value.TitleId;
	}

	public int GetMasterExp()
	{
		if (MasterInfo == null)
		{
			return 0;
		}
		PhantomBattleMasterInfo masterInfo = MasterInfo;
		if (masterInfo == null)
		{
			return 0;
		}
		return masterInfo.Exp;
	}

	public int GetMasterExpWeek()
	{
		PhantomBattleMasterInfo masterInfo = MasterInfo;
		if (masterInfo == null)
		{
			return 0;
		}
		return masterInfo.WeekRewardExp;
	}

	public List<int> GetMasterLevelRewardTakenIds()
	{
		if (MasterInfo == null)
		{
			return new List<int>();
		}
		return new List<int>((IEnumerable<int>)MasterInfo.RewardedPhantomBattleMasterLevelIds);
	}

	public bool GetMasterLevelRewardIfTaken(int levelConfigId)
	{
		return GetMasterLevelRewardTakenIds().Contains(levelConfigId);
	}

	public void UpdateMasterLevelByConfigId(int levelConfigId)
	{
		if (MasterInfo != null)
		{
			RepeatedField<int> rewardedPhantomBattleMasterLevelIds = MasterInfo.RewardedPhantomBattleMasterLevelIds;
			if (!rewardedPhantomBattleMasterLevelIds.Contains(levelConfigId))
			{
				rewardedPhantomBattleMasterLevelIds.Add(levelConfigId);
				EventSystem.Instance.Emit(EEventName.OnPhantomArenaMasterInfoUpdate);
			}
		}
	}

	public void SetLastUsedDeckServerId(int deckServerId)
	{
		if (MasterInfo == null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)44, "设置召唤师上次使用的卡组失败，召唤师信息未初始化", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			MasterInfo.LastUseCardGroupIndex = deckServerId;
		}
	}

	public int GetLastUsedDeckServerId()
	{
		if (MasterInfo == null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)44, "获取召唤师上次使用的卡组失败，召唤师信息未初始化", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		return MasterInfo.LastUseCardGroupIndex;
	}

	public int GetLastUsedCardRoleId()
	{
		if (MasterInfo == null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)44, "获取召唤师上次使用的角色失败，召唤师信息未初始化", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		return MasterInfo.LastUseCardRoleId;
	}

	public void UpdateTaskInfo(ActivityTask[] taskInfos)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityTask val in taskInfos)
		{
			Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(val.Id);
			if (!taskConfigById.HasValue)
			{
				continue;
			}
			TaskMap[val.Id] = val;
			Dictionary<int, List<int>> taskTab = TaskTab;
			PhantomBattleTask value = taskConfigById.Value;
			if (!taskTab.ContainsKey(value.TaskType))
			{
				value = taskConfigById.Value;
				if (value.TaskType == 0)
				{
					SpecialTaskId = val.Id;
				}
				else
				{
					Dictionary<int, List<int>> taskTab2 = TaskTab;
					value = taskConfigById.Value;
					taskTab2[value.TaskType] = new List<int>();
				}
			}
			value = taskConfigById.Value;
			if (value.TaskType != 0)
			{
				Dictionary<int, List<int>> taskTab3 = TaskTab;
				value = taskConfigById.Value;
				if (!taskTab3[value.TaskType].Contains(val.Id))
				{
					Dictionary<int, List<int>> taskTab4 = TaskTab;
					value = taskConfigById.Value;
					taskTab4[value.TaskType].Add(val.Id);
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> item in TaskTab)
		{
			SortTaskList(item.Key);
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaTaskAwardUpdate, Id);
	}

	private void SortTaskList(int tabId)
	{
		if (!TaskTab.ContainsKey(tabId))
		{
			return;
		}
		List<int> list = TaskTab[tabId];
		list.Sort((int a, int b) =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Invalid comparison between Unknown and I4
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Invalid comparison between Unknown and I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			ActivityTask val = TaskMap[a];
			ActivityTask val2 = TaskMap[b];
			if (val.Status == val2.Status)
			{
				return a - b;
			}
			int num = ((val == null || (int)val.Status != 1) ? ((val != null && (int)val.Status == 0) ? 1 : 2) : 0);
			int num2 = ((val2 == null || (int)val2.Status != 1) ? ((val2 != null && (int)val2.Status == 0) ? 1 : 2) : 0);
			return num - num2;
		});
		TaskTab[tabId] = list;
	}

	public void UpdateTaskByIdList(List<int> taskIdList)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (int taskId in taskIdList)
		{
			Nullable taskConfigById = PhantomArenaConfig.Instance.GetTaskConfigById(taskId);
			TaskMap[taskId].Status = (ActivityTaskState)2;
			PhantomBattleTask value = taskConfigById.Value;
			SortTaskList(value.TaskType);
		}
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaTaskAwardUpdate, Id);
	}

	public Dictionary<int, List<int>> GetTaskTabMap()
	{
		return TaskTab;
	}

	public Dictionary<int, ActivityTask> GetTaskMap()
	{
		return TaskMap;
	}

	public ActivityTask GetSpecialTask()
	{
		if (!TaskMap.ContainsKey(SpecialTaskId))
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)72, "特殊任务不存在", new ReadOnlySpan<(string, object)>(("SpecialTaskId", (object)SpecialTaskId)));
			return null;
		}
		return TaskMap[SpecialTaskId];
	}

	public List<int> GetAllCanReceiveTaskIdsByTabId(int tabId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		if (!TaskTab.ContainsKey(tabId))
		{
			return new List<int>();
		}
		List<int> list = TaskTab[tabId];
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			if (TaskMap.ContainsKey(item))
			{
				ActivityTask val = TaskMap[item];
				if (val != null && (int)val.Status == 1)
				{
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	public int GetCurrencyId()
	{
		return CurrencyItem;
	}

	public int GetShopId()
	{
		return ShopId;
	}

	public bool GetActivityTipNeedShowState()
	{
		if (CheckIfInOpenTime() && CheckIfInShowTime())
		{
			return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
		}
		return false;
	}

	public void CacheActivityTipShowState()
	{
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
	}

	public override bool GetExternalButtonRedPointState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)Type == 70)
		{
			return PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityRedDot(Id);
		}
		return PhantomArenaModel.Instance.GetPhantomArenaActivityRedDot(Id);
	}

	public override int GetExternalButtonRedPointId()
	{
		return Id;
	}
}
