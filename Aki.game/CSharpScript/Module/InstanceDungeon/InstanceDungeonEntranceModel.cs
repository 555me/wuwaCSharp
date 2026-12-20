using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Inventory;
using Google.Protobuf.Collections;

namespace CSharpScript.Module.InstanceDungeon;

[Model(0)]
public class InstanceDungeonEntranceModel : ModelBase
{
	private int EntranceIdInternal;

	private int InstanceIdInternal;

	private int SelectInstanceIdInternal;

	private int LastInstanceIdInternal;

	private TransitionOptionPb? TransitionOptionInternal;

	public bool IsBanMapSound;

	private List<int> EntranceInstanceIdListInternal = new List<int>();

	private long EntranceEndTimeInternal;

	private readonly Dictionary<int, long> InstanceResetTimeInternal = new Dictionary<int, long>();

	private readonly Dictionary<int, ArchiveType> DungeonArchiveInfoMap = new Dictionary<int, ArchiveType>();

	private readonly HashSet<int> DungeonArchiveExpireShowFlagSet = new HashSet<int>();

	private readonly Dictionary<int, InstanceDungeonData> InstanceDataMap = new Dictionary<int, InstanceDungeonData>();

	private readonly HashSet<int> PassedInstanceIds = new HashSet<int>();

	private readonly List<TItem> SettleRewardItemListInternal = new List<TItem>();

	private EInstanceMatchState MatchingState;

	private int MatchingTimeInternal;

	private TimerHandle? MatchingTimerInternal;

	public Func<bool>? OnStopTimer;

	public Action? OnStopHandle;

	private int MatchingId;

	private bool EditBattleTeamMatchingInternal;

	private int EntityId;

	private static InstanceDungeonEntranceModel? _Instance;

	public int EntranceId
	{
		get
		{
			return EntranceIdInternal;
		}
		set
		{
			EntranceIdInternal = value;
		}
	}

	public int InstanceId
	{
		get
		{
			return InstanceIdInternal;
		}
		set
		{
			InstanceIdInternal = value;
		}
	}

	public int SelectInstanceId
	{
		get
		{
			return SelectInstanceIdInternal;
		}
		set
		{
			SelectInstanceIdInternal = value;
			EventSystem.Instance.Emit(EEventName.OnSelectInstance);
		}
	}

	public int LastInstanceId
	{
		get
		{
			return LastInstanceIdInternal;
		}
		set
		{
			LastInstanceIdInternal = value;
		}
	}

	public TransitionOptionPb? TransitionOption
	{
		get
		{
			return TransitionOptionInternal;
		}
		set
		{
			TransitionOptionInternal = value;
		}
	}

	public List<int> EntranceInstanceIdList
	{
		get
		{
			return EntranceInstanceIdListInternal;
		}
		set
		{
			EntranceInstanceIdListInternal = value;
		}
	}

	public long EntranceEndTime
	{
		get
		{
			return EntranceEndTimeInternal;
		}
		set
		{
			EntranceEndTimeInternal = value;
		}
	}

	public TItem[] SettleRewardItemList => SettleRewardItemListInternal.ToArray();

	public bool IsNeedErrorCodeForEnterInstance
	{
		get
		{
			if (EntranceId == 9000)
			{
				return false;
			}
			return true;
		}
	}

	public int MatchingTime
	{
		get
		{
			return MatchingTimeInternal;
		}
		set
		{
			MatchingTimeInternal = value;
		}
	}

	public TimerHandle? MatchingTimer
	{
		get
		{
			return MatchingTimerInternal;
		}
		set
		{
			MatchingTimerInternal = value;
		}
	}

	public bool EditBattleTeamMatching => EditBattleTeamMatchingInternal;

	public int EntranceEntityId
	{
		get
		{
			return EntityId;
		}
		set
		{
			EntityId = value;
		}
	}

	public static InstanceDungeonEntranceModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		int matchingId = GetMatchingId();
		if (matchingId != 0 && GetMatchingState() == EInstanceMatchState.Matching)
		{
			InstanceDungeonEntranceController.Instance.HandleTipsExitMatchId = matchingId;
		}
		CancelMatchingTimer();
		return true;
	}

	public long? GetInstanceResetTime(int instanceId)
	{
		if (!InstanceResetTimeInternal.TryGetValue(instanceId, out var value))
		{
			return null;
		}
		return value;
	}

	public void SetInstanceResetTime(int instanceId, long time)
	{
		InstanceResetTimeInternal[instanceId] = time;
	}

	public ArchiveType GetDungeonArchiveType(int dungeonId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!DungeonArchiveInfoMap.TryGetValue(dungeonId, out var value))
		{
			return (ArchiveType)0;
		}
		return value;
	}

	public bool IsDungeonArchiveExpire(int dungeonId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		ArchiveType dungeonArchiveType = GetDungeonArchiveType(dungeonId);
		if ((int)dungeonArchiveType != 1)
		{
			return (int)dungeonArchiveType > 0;
		}
		return false;
	}

	public string GetDungeonArchiveExpireLocalTips(int dungeonId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ArchiveType dungeonArchiveType = GetDungeonArchiveType(dungeonId);
		if ((int)dungeonArchiveType == 3)
		{
			return "instance_Record_Clear1";
		}
		if ((int)dungeonArchiveType == 2)
		{
			return "instance_Record_Clear2";
		}
		if ((int)dungeonArchiveType == 4)
		{
			return "instance_Record_Clear3";
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dungeonId", dungeonId);
		buffer[1] = ("archiveType", dungeonArchiveType);
		instance.Warn((ELogModule)105, (ELogAuthor)64, "副本入口->获取副本存档文本提示失败，出现了未处理的存档类型", (ReadOnlySpan<(string, object)>)buffer);
		return "";
	}

	public bool HasDungeonArchive(int dungeonId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		return (int)GetDungeonArchiveType(dungeonId) == 1;
	}

	public bool IsDungeonSupportArchive(int dungeonId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId <= 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(dungeonId);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.SaveDays;
		}
		return num > 0;
	}

	public bool IsDungeonSupportAndWithoutArchive(int dungeonId)
	{
		bool flag = IsDungeonSupportArchive(dungeonId);
		bool flag2 = HasDungeonArchive(dungeonId);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	public bool IsDungeonArchiveActivate(int dungeonId)
	{
		if (!OnlineModel.Instance.GetIsTeamModel())
		{
			return IsDungeonSupportArchive(dungeonId);
		}
		return false;
	}

	public void SetDungeonArchiveInfo(int dungeonId, int archiveType)
	{
		DungeonArchiveInfoMap[dungeonId] = (ArchiveType)archiveType;
	}

	public bool IsDungeonArchiveExpireTipsShow(int dungeonId)
	{
		return DungeonArchiveExpireShowFlagSet.Contains(dungeonId);
	}

	public void SetDungeonArchiveExpireTipsShow(int dungeonId)
	{
		DungeonArchiveExpireShowFlagSet.Add(dungeonId);
	}

	public void ClearDungeonArchiveInfo()
	{
		DungeonArchiveInfoMap.Clear();
		DungeonArchiveExpireShowFlagSet.Clear();
	}

	public bool IsInstancePassed(int instanceId)
	{
		return PassedInstanceIds.Contains(instanceId);
	}

	public void InitPassedInstanceIds(IEnumerable<int> instanceIds)
	{
		PassedInstanceIds.Clear();
		PassedInstanceIds.UnionWith(instanceIds);
	}

	public bool AddPassedInstanceId(int instanceId)
	{
		if (instanceId > 0)
		{
			return PassedInstanceIds.Add(instanceId);
		}
		return false;
	}

	public InstanceDungeonData? GetInstanceData(int shareId)
	{
		if (shareId == 0)
		{
			return null;
		}
		if (!InstanceDataMap.TryGetValue(shareId, out InstanceDungeonData value))
		{
			InstanceDungeonData instanceDungeonData = new InstanceDungeonData(shareId);
			InstanceDataMap[shareId] = instanceDungeonData;
			return instanceDungeonData;
		}
		return value;
	}

	public void SetInstanceData(InstEnterInfoPb data)
	{
		int id = data.Id;
		if (id != 0)
		{
			if (!InstanceDataMap.TryGetValue(id, out InstanceDungeonData value))
			{
				value = new InstanceDungeonData(id);
				InstanceDataMap[id] = value;
			}
			value.ChallengedTimes = data.EnterCount;
		}
	}

	public void MatchingTimeIncrease()
	{
		MatchingTimeInternal++;
	}

	public void CancelMatchingTimer()
	{
		if (MatchingTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(MatchingTimer);
		}
		if (OnStopHandle != null)
		{
			OnStopHandle();
		}
		OnStopTimer = null;
		OnStopHandle = null;
		MatchingTimer = null;
		SetMatchingState(EInstanceMatchState.Default);
		SetMatchingId(0);
		EventSystem.Instance.Emit(EEventName.OnMatchingChange);
	}

	public EInstanceMatchState GetMatchingState()
	{
		return MatchingState;
	}

	public void SetMatchingState(EInstanceMatchState newState)
	{
		MatchingState = newState;
	}

	public int GetMatchingId()
	{
		return MatchingId;
	}

	public void SetMatchingId(int newId)
	{
		MatchingId = newId;
	}

	public void InitInstanceDataList(IEnumerable<InstEnterInfoPb> dataList)
	{
		foreach (InstEnterInfoPb data in dataList)
		{
			SetInstanceData(data);
		}
	}

	public int? GetInstancePowerCost(int configId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (configId <= 0)
		{
			return 0;
		}
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(configId).Value;
		int rewardId = value.RewardId;
		if (rewardId <= 0)
		{
			return 0;
		}
		Nullable exchangeRewardInfo = LevelPlayConfig.Instance.GetExchangeRewardInfo(rewardId);
		if (exchangeRewardInfo.HasValue)
		{
			ExchangeReward value2 = exchangeRewardInfo.Value;
			if (value2.CostLength != 0)
			{
				int num = 5;
				value2 = exchangeRewardInfo.Value;
				return value2.GetCost(num);
			}
		}
		return 0;
	}

	public void SetEditBattleTeamMatching(bool bMatching)
	{
		EditBattleTeamMatchingInternal = bMatching;
		EventSystem.Instance.Emit(EEventName.MatchTeamFlagChange, bMatching);
	}

	public void SyncSettleRewardItemList(MapField<int, RewardItemInfoList> data)
	{
		SettleRewardItemListInternal.Clear();
		foreach (KeyValuePair<int, RewardItemInfoList> datum in data)
		{
			RewardItemInfoList value = datum.Value;
			RepeatedField<RewardItemInfo> val = ((value != null) ? value.ItemList : null);
			if (val == null)
			{
				continue;
			}
			foreach (RewardItemInfo item in val)
			{
				SettleRewardItemListInternal.Add(new TItem(new InventoryDefine.GetItemData(item.ItemId, 0), item.Count));
			}
		}
	}

	public List<int>? GetSortedEntranceInstanceIdList(int entranceId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonEntranceConfig.Instance.GetConfig(entranceId);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.InstanceDungeonListIter();
		}
		IEnumerable<int> enumerable = (IEnumerable<int>)obj;
		if (enumerable == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in enumerable)
		{
			if (CheckInstanceCanChallenge(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Dictionary<int, int>? GetSortedByTitleEntranceInstanceIdList(int entranceId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		List<int> entranceInstanceIdList = EntranceInstanceIdList;
		if (entranceInstanceIdList == null)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in entranceInstanceIdList)
		{
			InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(item).Value;
			int title = value.Title;
			dictionary[item] = title;
		}
		return dictionary;
	}

	public bool CheckInstanceFinished(int instanceId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int enterControlId = value.EnterControlId;
		if (enterControlId == 0)
		{
			return false;
		}
		int challengedTimes = GetInstanceData(enterControlId).ChallengedTimes;
		InstanceEnterControl value2 = InstanceDungeonConfig.Instance.GetCountConfig(enterControlId).Value;
		return value2.EnterCount <= challengedTimes;
	}

	public bool CheckInstanceCanChallenge(int instanceId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int enterControlId = value.EnterControlId;
		if (enterControlId == 0)
		{
			return true;
		}
		return GetInstanceData(enterControlId)?.CanChallenge ?? true;
	}

	public bool CheckInstanceLevelTooLow(int instanceId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.DropVisionLimit;
		}
		int? num2 = num;
		if ((!num2.HasValue || num2.GetValueOrDefault() == 0) ? true : false)
		{
			return false;
		}
		int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(instanceId);
		if (unlockCondition == null)
		{
			return false;
		}
		return WorldLevelModel.Instance.OriginWorldLevel > unlockCondition[1] + num2.Value;
	}

	public bool CheckInstanceCanReward(int instanceId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int enterControlId = value.EnterControlId;
		if (enterControlId == 0)
		{
			return true;
		}
		return GetInstanceData(enterControlId)?.CanReward ?? true;
	}

	public bool CheckInstanceUnlock(int instanceId)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(instanceId);
		if (unlockCondition == null || unlockCondition.Length == 0)
		{
			return true;
		}
		switch (unlockCondition[0])
		{
		case 1:
			return PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Level) >= unlockCondition[1];
		case 2:
			return WorldLevelModel.Instance.CurWorldLevel >= unlockCondition[1];
		case 3:
		{
			if ((int)QuestNewModel.Instance.GetQuestState(unlockCondition[1]) == 3)
			{
				return true;
			}
			Quest quest = QuestNewModel.Instance.GetQuest(unlockCondition[1]);
			if (quest == null || !quest.IsProgressing)
			{
				return false;
			}
			return quest.GetNode(unlockCondition[2])?.IsSuccess ?? false;
		}
		case 4:
			return ExchangeRewardModel.Instance?.IsFinishInstance(unlockCondition[1]) ?? false;
		case 5:
			return ActivityModel.Instance.GetActivityLevelUnlockState(unlockCondition[1], unlockCondition[2]);
		case 6:
			return TowerDefenseModel.Instance.GetInstanceUnlockState(unlockCondition[1], unlockCondition[2]);
		default:
			return true;
		}
	}

	public (List<TItem>, bool) GetInstanceDungeonReward(int id)
	{
		int? instanceRewardId = InstanceDungeonConfig.Instance.GetInstanceRewardId(id);
		int? instanceFirstRewardId = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(id);
		bool num = instanceFirstRewardId > 0;
		bool flag = instanceRewardId > 0;
		bool flag2 = ExchangeRewardModel.Instance.IsFinishInstance(id);
		List<TItem> exchangeRewardPreviewRewardList = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceFirstRewardId.GetValueOrDefault());
		List<TItem> exchangeRewardPreviewRewardList2 = ExchangeRewardConfig.Instance.GetExchangeRewardPreviewRewardList(instanceRewardId.GetValueOrDefault());
		if (num & flag)
		{
			if (!flag2)
			{
				List<TItem> list = new List<TItem>();
				list.AddRange(exchangeRewardPreviewRewardList);
				list.AddRange(exchangeRewardPreviewRewardList2);
				return (list, false);
			}
			return (exchangeRewardPreviewRewardList2, false);
		}
		if (!flag)
		{
			return (exchangeRewardPreviewRewardList, flag2);
		}
		return (exchangeRewardPreviewRewardList2, false);
	}

	public bool IsMowingInstanceDungeon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 19;
	}

	public bool IsFarmGoldInstanceDungeon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InstSubType == 25;
	}

	public bool IsSpecificInstanceDungeonBySubType(EDungeonSubType subType)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (SelectInstanceId == 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(SelectInstanceId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.InstSubType;
		}
		return num == (int?)subType;
	}

	public string? GetUnlockTextIdById(int instanceId)
	{
		int? num = InstanceDungeonEntranceConfig.Instance?.GetEntranceIdByInstanceId(instanceId);
		if (!num.HasValue)
		{
			return null;
		}
		if (num == 9000)
		{
			return SolarSpeedModel.Instance.GetInstanceUnlockTextIdByInstanceId(instanceId);
		}
		return InstanceDungeonConfig.Instance.GetUnlockConditionGroupHintText(instanceId);
	}

	public string[]? GetUnlockArgsById(int instanceId)
	{
		int? num = InstanceDungeonEntranceConfig.Instance?.GetEntranceIdByInstanceId(instanceId);
		if (!num.HasValue)
		{
			return null;
		}
		if (num == 9000)
		{
			return SolarSpeedModel.Instance.GetInstanceUnlockArgsByInstanceId(instanceId);
		}
		return null;
	}

	public static InstanceDungeonEntranceModel GetOrCreateInstance()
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
		_Instance = new InstanceDungeonEntranceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonEntranceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
