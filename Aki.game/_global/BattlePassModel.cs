using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;

[Model(0)]
public class BattlePassModel : ModelBase
{
	private const int GIFT_ID = 301;

	public bool IsRequiringViewData;

	private bool InTimeRange;

	public int IncreasedLevelToShow;

	private List<WeaponDataBase>? WeaponDataList;

	private long WarningTime;

	private bool HadEnterInternal;

	private bool? PayButtonRedDotStateInternal;

	private int WeekExpLimitValue;

	private int AllExpLimitValue;

	private int GiftId;

	private long DayEndTime;

	private long WeekEndTime;

	public List<BattlePassRewardData> RewardDataList;

	public int BattlePassId;

	private int MaxLevel;

	public List<int> StageLevelList;

	private int CurrentBattlePassLevel;

	private int CurrentWeekExp;

	private int CurrentLevelExp;

	private BattlePassPayStatus BattlePassType;

	private long BattlePassStartTime;

	private long BattlePassEndTime;

	private int MaxWeekExp;

	private int MaxLevelExp;

	public Dictionary<int, BattlePassTaskData> BattlePassTaskMap;

	private int? RemindLevelInternal;

	private static BattlePassModel? _Instance;

	public int PrimaryItemId => ConfigCommonParamById.GetIntArrayConfig("PrimaryGiftItem")[0];

	public int AdvanceItemId => ConfigCommonParamById.GetIntArrayConfig("AdvancedGiftItem")[0];

	public bool HadEnter
	{
		get
		{
			return HadEnterInternal;
		}
		set
		{
			if (HadEnterInternal != value)
			{
				HadEnterInternal = value;
				EventSystem.Instance.Emit(EEventName.BattlePassHadEnterUpdate);
			}
		}
	}

	public bool PayButtonRedDotState
	{
		get
		{
			if (!PayButtonRedDotStateInternal.HasValue)
			{
				PayButtonRedDotStateInternal = LocalStorage.GetPlayer(ELocalStoragePlayerKey.BattlePassPayButton, defaultValue: true);
			}
			return PayButtonRedDotStateInternal.Value;
		}
		set
		{
			if (PayButtonRedDotStateInternal != value)
			{
				PayButtonRedDotStateInternal = value;
				EventSystem.Instance.Emit(EEventName.BattlePassHadEnterUpdate);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.BattlePassPayButton, PayButtonRedDotStateInternal);
			}
		}
	}

	public int BattlePassLevel
	{
		get
		{
			return CurrentBattlePassLevel;
		}
		set
		{
			CurrentBattlePassLevel = value;
		}
	}

	public int WeekExp
	{
		get
		{
			return CurrentWeekExp;
		}
		set
		{
			CurrentWeekExp = value;
		}
	}

	public int LevelExp
	{
		get
		{
			return CurrentLevelExp;
		}
		set
		{
			CurrentLevelExp = value;
		}
	}

	public BattlePassPayStatus PayType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return BattlePassType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			BattlePassType = value;
		}
	}

	public int? RemindLevel => RemindLevelInternal;

	public static BattlePassModel Instance => _Instance;

	public bool GetInTimeRange()
	{
		return InTimeRange;
	}

	public void SetInTimeRange(bool value)
	{
		InTimeRange = value;
	}

	public long GetDayEndTime()
	{
		return DayEndTime;
	}

	public long GetWeekEndTime()
	{
		return WeekEndTime;
	}

	public int GetGiftId()
	{
		return GiftId;
	}

	public List<WeaponDataBase> GetWeaponDataList()
	{
		if (WeaponDataList == null)
		{
			WeaponDataList = new List<WeaponDataBase>();
			foreach (int item in ConfigCommonParamById.GetIntArrayConfig("BattlePassUnlockWeapons"))
			{
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				weaponTrialData.SetTrialId(item);
				WeaponDataList.Add(weaponTrialData);
			}
		}
		return WeaponDataList;
	}

	public BattlePassRewardData? GetRewardData(int level)
	{
		if (level - 1 >= 0 && level - 1 < RewardDataList.Count)
		{
			BattlePassRewardData battlePassRewardData = RewardDataList[level - 1];
			if (battlePassRewardData == null)
			{
				Log.Instance.Warn((ELogModule)4, (ELogAuthor)10, "战令奖励数据 没有这个等级的", new ReadOnlySpan<(string, object)>(("level", (object)level)));
				return null;
			}
			return battlePassRewardData;
		}
		Log.Instance.Warn((ELogModule)4, (ELogAuthor)10, "战令奖励数据 没有这个等级的", new ReadOnlySpan<(string, object)>(("level", (object)level)));
		return null;
	}

	public int GetMaxLevel()
	{
		return MaxLevel;
	}

	public bool IsLevelMax()
	{
		return CurrentBattlePassLevel >= MaxLevel;
	}

	public bool IsWeekMax()
	{
		return WeekExp >= MaxWeekExp;
	}

	public int GetNextStageLevel(int currentLevel)
	{
		if (currentLevel == 0)
		{
			return 0;
		}
		int result = 0;
		foreach (int stageLevel in StageLevelList)
		{
			if (stageLevel > currentLevel)
			{
				result = stageLevel;
				break;
			}
		}
		return result;
	}

	public void InitBattlePassConfigData()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		int battlePassId = BattlePassId;
		RewardDataList.Clear();
		Nullable battlePassData = BattlePassConfig.Instance.GetBattlePassData(battlePassId);
		BattlePass value = battlePassData.Value;
		MaxLevel = value.LevelLimit;
		BattlePassConfig instance = BattlePassConfig.Instance;
		value = battlePassData.Value;
		foreach (BattlePassReward allRewardDatum in instance.GetAllRewardData(value.BattlePassRewardId))
		{
			BattlePassReward current = allRewardDatum;
			if (current.Level > MaxLevel)
			{
				continue;
			}
			BattlePassRewardData battlePassRewardData = new BattlePassRewardData(current.Level);
			foreach (KeyValuePair<int, int> item in current.FreeReward())
			{
				BattlePassRewardItem battlePassRewardItem = new BattlePassRewardItem(item.Key, item.Value);
				if (BattlePassLevel >= current.Level)
				{
					battlePassRewardItem.ItemType = EBattlePassItemType.CanGet;
				}
				battlePassRewardData.FreeRewardItem.Add(battlePassRewardItem);
			}
			foreach (KeyValuePair<int, int> item2 in current.PayReward())
			{
				BattlePassRewardItem battlePassRewardItem2 = new BattlePassRewardItem(item2.Key, item2.Value);
				if (BattlePassLevel >= current.Level && (int)BattlePassType != 0)
				{
					battlePassRewardItem2.ItemType = EBattlePassItemType.CanGet;
				}
				battlePassRewardData.PayRewardItem.Add(battlePassRewardItem2);
			}
			if (current.IsMilestone)
			{
				StageLevelList.Add(current.Level);
			}
			RewardDataList.Add(battlePassRewardData);
		}
		value = battlePassData.Value;
		MaxWeekExp = value.WeekExpLimit;
		value = battlePassData.Value;
		MaxLevelExp = value.LevelUpExp;
		UpdateLimitValue();
	}

	private void UpdateLimitValue()
	{
		AllExpLimitValue = MaxLevelExp * (MaxLevel - CurrentBattlePassLevel) - LevelExp;
		WeekExpLimitValue = MaxWeekExp - WeekExp;
	}

	private (int, int) GetTasksExp(List<int> taskIdList)
	{
		int num = 0;
		int num2 = 0;
		foreach (int taskId in taskIdList)
		{
			BattlePassTaskData taskData = GetTaskData(taskId);
			num += taskData.Exp;
			num2 += ((taskData.UpdateType != EBattlePassTaskUpdateState.Always) ? taskData.Exp : 0);
		}
		return (num, num2);
	}

	public void TryRequestTaskList(List<int> taskIdList)
	{
		(int, int) tasksExp = GetTasksExp(taskIdList);
		int item = tasksExp.Item1;
		int item2 = tasksExp.Item2;
		int num = item - Math.Max(0, item2 - WeekExpLimitValue);
		if (IsLevelMax() || num > AllExpLimitValue)
		{
			GenericPromptController.Instance.ShowPromptByCode("BattlePassExpMax");
			BattlePassController.Instance.RequestBattlePassTaskTake(taskIdList);
		}
		else if (item2 > WeekExpLimitValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(IsWeekMax() ? EConfirmBoxConfigId.TakeExpSureTip : EConfirmBoxConfigId.TakeExpOverSureTip);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				GenericPromptController.Instance.ShowPromptByCode("BattlePassWeeklyExpMax");
				BattlePassController.Instance.RequestBattlePassTaskTake(taskIdList);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			BattlePassController.Instance.RequestBattlePassTaskTake(taskIdList);
		}
	}

	public void UpdateBattlePassRewardDataFromResponse(IList<PbBattlePassReward>? responseDataList)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (responseDataList == null || responseDataList.Count == 0)
		{
			return;
		}
		foreach (PbBattlePassReward responseData in responseDataList)
		{
			TakeReward(responseData.Type, responseData.Level, responseData.ItemId);
		}
	}

	public void UpdateRewardDataWithTargetLevel(int targetLevel)
	{
		for (int i = 1; i <= targetLevel; i++)
		{
			SetRewardCanGet(i);
		}
	}

	private void SetRewardCanGet(int level, bool force = false)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (level - 1 < 0 || level - 1 >= RewardDataList.Count)
		{
			return;
		}
		BattlePassRewardData battlePassRewardData = RewardDataList[level - 1];
		if (battlePassRewardData == null)
		{
			return;
		}
		foreach (BattlePassRewardItem item in battlePassRewardData.FreeRewardItem)
		{
			if ((item.ItemType == EBattlePassItemType.Locked) | force)
			{
				item.ItemType = EBattlePassItemType.CanGet;
			}
		}
		if ((int)PayType == 0)
		{
			return;
		}
		foreach (BattlePassRewardItem item2 in battlePassRewardData.PayRewardItem)
		{
			if ((item2.ItemType == EBattlePassItemType.Locked) | force)
			{
				item2.ItemType = EBattlePassItemType.CanGet;
			}
		}
	}

	public void TakeReward(BattlePassType battlePassType, int level, int itemId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		BattlePassRewardData rewardData = GetRewardData(level);
		BattlePassRewardItem battlePassRewardItem = null;
		battlePassRewardItem = (((int)battlePassType != 0) ? rewardData.GetPayRewardItem(itemId) : rewardData.GetFreeRewardItem(itemId));
		if (battlePassRewardItem != null)
		{
			battlePassRewardItem.ItemType = EBattlePassItemType.HasGet;
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("battlePassType", battlePassType);
		buffer[1] = ("level", level);
		buffer[2] = ("itemId from server", itemId);
		instance.Error((ELogModule)4, (ELogAuthor)65, "【TakeReward】战令奖励数据 没有这个奖励的配置", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnResponseTakeReward(BattlePassType battlePassType, int level, int itemId, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TakeReward(battlePassType, level, itemId);
		EventSystem.Instance.Emit(EEventName.GetBattlePassRewardEvent, (int?)gridIndex);
	}

	public long GetBattlePassStartTime()
	{
		return BattlePassStartTime;
	}

	public long GetBattlePassEndTime()
	{
		return BattlePassEndTime;
	}

	public bool InBattlePassInWarningTime()
	{
		return TimeUtil.Instance.GetServerTime() > (double)WarningTime;
	}

	private void SetBattlePassStartTime(long value)
	{
		BattlePassStartTime = MathUtils.Instance.LongToBigInt(value);
	}

	private void SetBattlePassEndTime(long value)
	{
		BattlePassEndTime = MathUtils.Instance.LongToBigInt(value);
		WarningTime = BattlePassEndTime - ConfigCommonParamById.GetIntConfig("BattlePassSettleBugTime").Value * 3600;
	}

	public void SetDayEndTime(long value)
	{
		DayEndTime = MathUtils.Instance.LongToBigInt(value);
	}

	public void SetWeekEndTime(long value)
	{
		WeekEndTime = MathUtils.Instance.LongToBigInt(value);
	}

	public int GetMaxWeekExp()
	{
		return MaxWeekExp;
	}

	public int GetMaxLevelExp()
	{
		return MaxLevelExp;
	}

	public string GetPassPayBtnKey()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		BattlePassPayStatus battlePassType = BattlePassType;
		return (int)battlePassType switch
		{
			0 => "Text_BattlePassBuyButton1_Text", 
			1 => "Text_BattlePassBuyButton2_Text", 
			2 => "Text_BattlePassBuyButton3_Text", 
			_ => "", 
		};
	}

	protected override bool OnInit()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GiftId = 301;
		RewardDataList = new List<BattlePassRewardData>();
		StageLevelList = new List<int>();
		BattlePassTaskMap = new Dictionary<int, BattlePassTaskData>();
		HadEnterInternal = true;
		BattlePassType = (BattlePassPayStatus)0;
		return true;
	}

	public int GetBattlePassRemainTime()
	{
		return (int)TimeUtil.Instance.CalculateHourGapBetweenNow(BattlePassEndTime, isFuture: true);
	}

	public double GetBattlePassRemainTimeSecond()
	{
		double num = TimeUtil.Instance.GetServerTimeStamp() / (double)TimeUtil.Instance.InverseMillisecond;
		return (double)BattlePassEndTime - num;
	}

	public void GetTargetLevelRewardList(int targetLevel, List<TItem> rewardList)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		rewardList.Clear();
		int currentBattlePassLevel = CurrentBattlePassLevel;
		Dictionary<int, TItem> dictionary = new Dictionary<int, TItem>();
		for (int i = currentBattlePassLevel + 1; i <= targetLevel; i++)
		{
			BattlePassRewardData rewardData = GetRewardData(i);
			if (rewardData == null)
			{
				continue;
			}
			List<BattlePassRewardItem> list = new List<BattlePassRewardItem>();
			if ((int)BattlePassType == 0)
			{
				list.AddRange(rewardData.FreeRewardItem);
			}
			else
			{
				list.AddRange(rewardData.FreeRewardItem);
				list.AddRange(rewardData.PayRewardItem);
			}
			foreach (BattlePassRewardItem item in list)
			{
				int itemId = item.Item.Value.ItemData.ItemId;
				int count = item.Item.Value.Count;
				if (dictionary.TryGetValue(itemId, out var value))
				{
					dictionary[itemId] = new TItem(value.ItemData, value.Count + count);
				}
				else
				{
					dictionary.Add(itemId, new TItem(new InventoryDefine.GetItemData(itemId, 0), count));
				}
			}
		}
		foreach (KeyValuePair<int, TItem> item2 in dictionary)
		{
			rewardList.Add(item2.Value);
		}
		rewardList.Sort(compare);
		static int compare(TItem a, TItem b)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			ItemInfo value2 = InventoryConfig.Instance.GetItemConfig(a.ItemData.ItemId).Value;
			int qualityId = value2.QualityId;
			value2 = InventoryConfig.Instance.GetItemConfig(b.ItemData.ItemId).Value;
			int qualityId2 = value2.QualityId;
			if (qualityId == qualityId2)
			{
				return a.Count - b.Count;
			}
			return qualityId2 - qualityId;
		}
	}

	public BattlePassTaskData? GetTaskData(int id)
	{
		if (BattlePassTaskMap.TryGetValue(id, out BattlePassTaskData value))
		{
			return value;
		}
		return null;
	}

	public void GetTaskList(EBattlePassTaskUpdateState updateState, List<BattlePassTaskData> outArray)
	{
		outArray.Clear();
		foreach (KeyValuePair<int, BattlePassTaskData> item in BattlePassTaskMap)
		{
			if (item.Value.UpdateType == updateState)
			{
				outArray.Add(item.Value);
			}
		}
		outArray.Sort(compare);
		static int compare(BattlePassTaskData a, BattlePassTaskData b)
		{
			if (a.TaskState == EBattlePassTaskState.WaitTakeReward || b.TaskState == EBattlePassTaskState.FinishedAndHasTaken)
			{
				return -1;
			}
			if (a.TaskState == EBattlePassTaskState.FinishedAndHasTaken || b.TaskState == EBattlePassTaskState.WaitTakeReward)
			{
				return 1;
			}
			return 0;
		}
	}

	public EBattlePassTaskUpdateState[] GetTaskTypeList()
	{
		return new EBattlePassTaskUpdateState[3]
		{
			EBattlePassTaskUpdateState.EveryDay,
			EBattlePassTaskUpdateState.EveryWeek,
			EBattlePassTaskUpdateState.Always
		};
	}

	public int GetPrimaryBattlePassGoodsId()
	{
		return ConfigCommonParamById.GetIntConfig("PrimaryBattlePassShopId").Value;
	}

	public int GetHighBattlePassGoodsId()
	{
		return ConfigCommonParamById.GetIntConfig("AdvancedWithActive").Value;
	}

	public int GetSupplyBattlePassGoodsId()
	{
		return ConfigCommonParamById.GetIntConfig("AdvancedWithoutActive").Value;
	}

	public List<int> GetAllFinishedTask()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, BattlePassTaskData> item in BattlePassTaskMap)
		{
			if (item.Value.TaskState == EBattlePassTaskState.WaitTakeReward)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public bool CheckHasRewardWaitTake()
	{
		if (!GetInTimeRange())
		{
			return false;
		}
		foreach (BattlePassRewardData rewardData in RewardDataList)
		{
			foreach (BattlePassRewardItem item in rewardData.FreeRewardItem)
			{
				if (item.ItemType == EBattlePassItemType.CanGet)
				{
					return true;
				}
			}
			foreach (BattlePassRewardItem item2 in rewardData.PayRewardItem)
			{
				if (item2.ItemType == EBattlePassItemType.CanGet)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckHasTaskWaitTake()
	{
		if (MaxLevel == BattlePassLevel)
		{
			return false;
		}
		foreach (KeyValuePair<int, BattlePassTaskData> item in BattlePassTaskMap)
		{
			if (item.Value.TaskState == EBattlePassTaskState.WaitTakeReward)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHasTaskWaitTakeWithType(EBattlePassTaskUpdateState type)
	{
		if (!GetInTimeRange())
		{
			return false;
		}
		if (CurrentBattlePassLevel == MaxLevel)
		{
			return false;
		}
		foreach (KeyValuePair<int, BattlePassTaskData> item in BattlePassTaskMap)
		{
			if (type == item.Value.UpdateType && item.Value.TaskState == EBattlePassTaskState.WaitTakeReward)
			{
				return true;
			}
		}
		return false;
	}

	public void AddTaskDataFromProtocol(PbBattlePassTask task)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		int? intConfig = ConfigCommonParamById.GetIntConfig("BattlePassExp");
		Dictionary<int, BattlePassTaskData> battlePassTaskMap = BattlePassTaskMap;
		BattlePassTaskData battlePassTaskData = new BattlePassTaskData();
		battlePassTaskData.TaskId = task.Id;
		Nullable battlePassTask = BattlePassConfig.Instance.GetBattlePassTask(task.Id);
		BattlePassTask value = battlePassTask.Value;
		foreach (KeyValuePair<int, int> item2 in value.TaskReward())
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			if (item2.Key == intConfig)
			{
				battlePassTaskData.Exp += item2.Value;
			}
			battlePassTaskData.RewardItemList.Add(item);
		}
		battlePassTaskData.CurrentProgress = task.Current;
		battlePassTaskData.TargetProgress = task.Target;
		value = battlePassTask.Value;
		battlePassTaskData.UpdateType = (EBattlePassTaskUpdateState)value.UpdateType;
		value = battlePassTask.Value;
		int? skipId;
		if (value.JumpId != 0)
		{
			value = battlePassTask.Value;
			skipId = value.JumpId;
		}
		else
		{
			skipId = null;
		}
		battlePassTaskData.SkipId = skipId;
		if (!task.IsFinished)
		{
			battlePassTaskData.TaskState = EBattlePassTaskState.Running;
		}
		else if (task.IsTaken)
		{
			battlePassTaskData.TaskState = EBattlePassTaskState.FinishedAndHasTaken;
		}
		else
		{
			battlePassTaskData.TaskState = EBattlePassTaskState.WaitTakeReward;
		}
		battlePassTaskMap[task.Id] = battlePassTaskData;
	}

	public void SetDataFromBattlePassResponse(BattlePassResponse response)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		PbBattlePass battlePass = response.BattlePass;
		InTimeRange = battlePass.InTimeRange;
		if (!InTimeRange)
		{
			PayButtonRedDotState = false;
			return;
		}
		HadEnter = battlePass.HadEnter;
		BattlePassId = battlePass.Id;
		PayType = battlePass.PayStatus;
		BattlePassLevel = battlePass.Level;
		LevelExp = battlePass.Exp;
		WeekExp = battlePass.WeeklyTotalExp;
		SetBattlePassEndTime(battlePass.EndTime);
		SetBattlePassStartTime(battlePass.BeginTime);
		InitBattlePassConfigData();
		UpdateBattlePassRewardDataFromResponse((IList<PbBattlePassReward>?)(response.BattlePass.TakenRewards ?? null));
		if (!battlePass.HadEnter && battlePass.InTimeRange)
		{
			PayButtonRedDotState = true;
		}
		EventSystem.Instance.Emit(EEventName.ReceiveBattlePassDataEvent);
	}

	public void UpdateTaskDataFromBattlePassTaskTakeResponse(IReadOnlyList<int> ids)
	{
		Dictionary<int, BattlePassTaskData> battlePassTaskMap = BattlePassTaskMap;
		foreach (int id in ids)
		{
			if (battlePassTaskMap.TryGetValue(id, out var value))
			{
				value.TaskState = EBattlePassTaskState.FinishedAndHasTaken;
			}
		}
		EventSystem.Instance.Emit(EEventName.UpdateBattlePassTaskEvent);
	}

	public void UpdateExpDataFromBattlePassExpUpdateNotify(int level, int exp, int weekExp)
	{
		UpdateRewardDataWithTargetLevel(level);
		bool flag = level > BattlePassLevel;
		if (flag)
		{
			IncreasedLevelToShow += level - BattlePassLevel;
		}
		BattlePassLevel = level;
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnBattlePassLevelUpEvent);
		}
		LevelExp = exp;
		WeekExp = weekExp;
		UpdateLimitValue();
		EventSystem.Instance.Emit(EEventName.ReceiveBattlePassDataEvent);
	}

	public void UpdateRewardDataFromBattlePassTakeAllRewardResponse(BattlePassTakeAllRewardResponse response)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		foreach (PbBattlePassReward takenReward in response.TakenRewards)
		{
			TakeReward(takenReward.Type, takenReward.Level, takenReward.ItemId);
		}
		EventSystem.Instance.Emit(EEventName.ReceiveBattlePassDataEvent);
	}

	public void UpdateRewardDataFormFreeToPay()
	{
		for (int i = 1; i <= CurrentBattlePassLevel; i++)
		{
			BattlePassRewardData rewardData = GetRewardData(i);
			if (rewardData == null)
			{
				continue;
			}
			foreach (BattlePassRewardItem item in rewardData.PayRewardItem)
			{
				item.ItemType = EBattlePassItemType.CanGet;
			}
		}
	}

	public string? GetBattlePassIconPath()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable battlePassData = BattlePassConfig.Instance.GetBattlePassData(BattlePassId);
		if (battlePassData.HasValue)
		{
			BattlePass value = battlePassData.Value;
			return value.ExclusiveRewardPath;
		}
		return null;
	}

	public int GetCurrentShowLevel()
	{
		int num = 0;
		foreach (BattlePassRewardData rewardData in RewardDataList)
		{
			if (rewardData.IsThisType(EBattlePassItemType.CanGet))
			{
				num = rewardData.Level.Value;
				break;
			}
		}
		if (num == 0)
		{
			foreach (BattlePassRewardData rewardData2 in RewardDataList)
			{
				if (rewardData2.IsThisType(EBattlePassItemType.HasGet))
				{
					num = rewardData2.Level.Value;
				}
			}
		}
		if (num == 0)
		{
			num = 1;
		}
		return num;
	}

	public string GetHighBattlePassOriginalPrice()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int primaryBattlePassGoodsId = GetPrimaryBattlePassGoodsId();
		int? intConfig = ConfigCommonParamById.GetIntConfig("AdvancedWithoutActive");
		PayShopDirectGoods payShopDirectGoods = PayShopConfig.Instance.GetPayShopDirectGoods(primaryBattlePassGoodsId);
		int payId = payShopDirectGoods.PayId;
		Pay value = PayItemConfig.Instance.GetPayConf(payId).Value;
		float amount = value.Amount;
		payShopDirectGoods = PayShopConfig.Instance.GetPayShopDirectGoods(intConfig.Value);
		int payId2 = payShopDirectGoods.PayId;
		value = PayItemConfig.Instance.GetPayConf(payId2).Value;
		float amount2 = value.Amount;
		StringBuilder stringBuilder = new StringBuilder();
		string payShow = PayItemConfig.Instance.GetPayShow(payId2);
		stringBuilder.Append(PayItemConfig.Instance.GetPayShowCurrency());
		stringBuilder.Append(amount + amount2);
		return payShow;
	}

	public EConfirmBoxConfigId GetBattlePassItemConfirmId(int itemId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		if (!FunctionModel.Instance.IsOpen(10040))
		{
			return EConfirmBoxConfigId.BattlePassLock;
		}
		if (!GetInTimeRange())
		{
			return EConfirmBoxConfigId.BattlePassOutTime;
		}
		if (itemId == PrimaryItemId)
		{
			if ((int)Instance.PayType != 0)
			{
				return EConfirmBoxConfigId.BattlePassPrimaryRepeat;
			}
			if (Instance.InBattlePassInWarningTime())
			{
				return EConfirmBoxConfigId.BattlePassPrimaryTimeWarning;
			}
			return EConfirmBoxConfigId.BattlePassUsePrimary;
		}
		if ((int)Instance.PayType == 2)
		{
			return EConfirmBoxConfigId.BattlePassAdvanceRepeat;
		}
		if ((int)Instance.PayType == 1)
		{
			return EConfirmBoxConfigId.BattlePassUseUpgrade;
		}
		if (Instance.InBattlePassInWarningTime())
		{
			return EConfirmBoxConfigId.BattlePassAdvanceTimeWarning;
		}
		return EConfirmBoxConfigId.BattlePassUseAdvance;
	}

	public void TryAssignRemindLevel(int? level = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if ((int)PayType > 0)
		{
			RemindLevelInternal = null;
			return;
		}
		Nullable battlePassData = BattlePassConfig.Instance.GetBattlePassData(BattlePassId);
		int num;
		if (!battlePassData.HasValue)
		{
			num = 0;
		}
		else
		{
			BattlePass valueOrDefault = battlePassData.GetValueOrDefault();
			num = valueOrDefault.BattlePassRewardId;
		}
		int battlePassId = num;
		if (!level.HasValue)
		{
			foreach (BattlePassReward allRewardDatum in BattlePassConfig.Instance.GetAllRewardData(battlePassId))
			{
				BattlePassReward current = allRewardDatum;
				if (current.IsRemind && GetRewardData(current.Level).IsThisType(EBattlePassItemType.CanGet))
				{
					RemindLevelInternal = BattlePassLevel;
					return;
				}
			}
		}
		else
		{
			BattlePassRewardData? rewardData = GetRewardData(level.Value);
			if (rewardData != null && rewardData.IsThisType(EBattlePassItemType.CanGet))
			{
				foreach (BattlePassReward allRewardDatum2 in BattlePassConfig.Instance.GetAllRewardData(battlePassId))
				{
					BattlePassReward current2 = allRewardDatum2;
					if (current2.Level == level)
					{
						RemindLevelInternal = (current2.IsRemind ? new int?(BattlePassLevel) : ((int?)null));
						return;
					}
				}
			}
		}
		RemindLevelInternal = null;
	}

	public RewardItemData[] GetExtraRewardItems()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!RemindLevelInternal.HasValue)
		{
			return new RewardItemData[0];
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<RewardItemData> list = new List<RewardItemData>();
		Nullable battlePassData = BattlePassConfig.Instance.GetBattlePassData(BattlePassId);
		int num;
		if (!battlePassData.HasValue)
		{
			num = 0;
		}
		else
		{
			BattlePass valueOrDefault = battlePassData.GetValueOrDefault();
			num = valueOrDefault.BattlePassRewardId;
		}
		int battlePassId = num;
		foreach (BattlePassReward allRewardDatum in BattlePassConfig.Instance.GetAllRewardData(battlePassId))
		{
			BattlePassReward current = allRewardDatum;
			if (!(current.Level <= RemindLevelInternal))
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in current.PayReward())
			{
				if (dictionary.TryGetValue(item.Key, out var value))
				{
					dictionary[item.Key] = value + item.Value;
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			list.Add(new RewardItemData(item2.Key, item2.Value));
		}
		list.Sort((RewardItemData a, RewardItemData b) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			ItemInfo value2 = InventoryConfig.Instance.GetItemConfig(a.ConfigId).Value;
			int qualityId = value2.QualityId;
			value2 = InventoryConfig.Instance.GetItemConfig(b.ConfigId).Value;
			int qualityId2 = value2.QualityId;
			return (qualityId == qualityId2) ? (a.Count - b.Count) : (qualityId2 - qualityId);
		});
		return list.ToArray();
	}

	public static BattlePassModel GetOrCreateInstance()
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
		_Instance = new BattlePassModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattlePassModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
