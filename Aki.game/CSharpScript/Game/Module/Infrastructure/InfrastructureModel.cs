using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Infrastructure;

[Model(0)]
public class InfrastructureModel : ModelBase
{
	private int InteractingRoadIdInner;

	private InfrastructureLoadingPanel? LoadingPanel;

	private readonly Dictionary<int, InfrastructureDefine.IInfrRoadData> RoadDataMap = new Dictionary<int, InfrastructureDefine.IInfrRoadData>();

	private int TracedRoadIdInner;

	private int RecommendRoadIdInner;

	public bool NeedHighlightTrackedRoadInner;

	private long FireExpInner;

	private int FireLevelInner;

	private long FireLevelReachTimeInner;

	private InfrStatusPb FireStatusInner;

	private long MoneyCountInner;

	private long MoneyHistorySpentInner;

	private readonly Dictionary<int, InfrastructureDefine.IInfrLibraryTaskData> LibraryTaskDataMap = new Dictionary<int, InfrastructureDefine.IInfrLibraryTaskData>();

	private readonly Dictionary<int, InfrastructureDefine.IInfrLibraryTaskData> PhoneTaskDataMap = new Dictionary<int, InfrastructureDefine.IInfrLibraryTaskData>();

	private List<int> UnreadArchives = new List<int>();

	private InfrastructureActivityData? ActivityData;

	private static InfrastructureModel? _Instance;

	public int TracedRoadId => TracedRoadIdInner;

	public int RecommendRoadId => RecommendRoadIdInner;

	public long FireExp => FireExpInner;

	public int FireLevel
	{
		get
		{
			if (FireLevelInner <= 0)
			{
				return 1;
			}
			return FireLevelInner;
		}
	}

	public long FireLevelReachTime => FireLevelReachTimeInner;

	public InfrStatusPb FireStatus
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return FireStatusInner;
		}
	}

	public long MoneyCount => MoneyCountInner;

	public long MoneyHistorySpent => MoneyHistorySpentInner;

	public bool NeedHighlightTrackedRoad => NeedHighlightTrackedRoadInner;

	public int InteractingRoadId => InteractingRoadIdInner;

	public static InfrastructureModel Instance => _Instance;

	public void SetNeedHighlightTrackedRoad(bool value)
	{
		NeedHighlightTrackedRoadInner = value;
	}

	public int GetInfrRecordObservatoryLevel()
	{
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.InfrRecordObservatoryLevel, (EClientStorageSystemIdType)102);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)102) as ServerStorageNumber).Get() ?? 1;
	}

	public bool GetShopHasNewRedDot()
	{
		int infrRecordObservatoryLevel = GetInfrRecordObservatoryLevel();
		return FireLevel > infrRecordObservatoryLevel;
	}

	public void RefreshShopHasNewRedDot()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)102) as ServerStorageNumber).Set(FireLevel);
		EventSystem.Instance.Emit(EEventName.InfrastructureShopRedDotUpdate);
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	public bool GetLibraryTaskRedDot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in LibraryTaskDataMap.Values)
		{
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetPhoneTaskRedDot()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in PhoneTaskDataMap.Values)
		{
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetUnreadArchives()
	{
		return UnreadArchives;
	}

	public void SetArchiveRead(int[] archiveIds)
	{
		List<int> list = new List<int>();
		foreach (int unreadArchive in UnreadArchives)
		{
			if (Array.IndexOf(archiveIds, unreadArchive) < 0)
			{
				list.Add(unreadArchive);
			}
		}
		UnreadArchives = list;
	}

	public bool GetArchiveIsUnRead(int archiveId)
	{
		return UnreadArchives.Contains(archiveId);
	}

	public void SetInteractingRoadId(int roadId)
	{
		InteractingRoadIdInner = roadId;
	}

	protected override bool OnInit()
	{
		return true;
	}

	public void SetInfrastructureData(InfrPb data)
	{
		SetRoadData(data.RoadInfo);
		SetFireData(data.FireInfo);
		SetLibraryData(data.LibraryInfo);
	}

	public InfrastructureDefine.IInfrRoadData? GetRoadDataByRoadId(int roadId)
	{
		RoadDataMap.TryGetValue(roadId, out InfrastructureDefine.IInfrRoadData value);
		return value;
	}

	public void SetRoadData(InfrRoadPb data)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		RoadDataMap.Clear();
		foreach (InfrOneRoad road in data.Roads)
		{
			RoadDataMap[road.RoadId] = new InfrastructureDefine.InfrRoadData
			{
				RoadId = road.RoadId,
				Status = road.Status,
				CompleteTime = (int)MathUtils.Instance.LongToBigInt(road.CompleteTime),
				TotalGiftCount = (int)MathUtils.Instance.LongToBigInt(road.TotalGiftCount),
				LastGiftTime = (int)MathUtils.Instance.LongToBigInt(road.LastGiftTime)
			};
		}
		TracedRoadIdInner = data.ManualTraceRoad;
		RecommendRoadIdInner = data.RecommendRoad;
		EventSystem.Instance.Emit(EEventName.InfrastructureRoadDataUpdate);
	}

	public void ChangeTraceRoad(int roadId)
	{
		TracedRoadIdInner = roadId;
	}

	public List<int> GetHasUnlockRoadAndNotPlaySeqMark()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.InfrRoadMarkUnlockRecord, (EClientStorageSystemIdType)103);
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)103) as ServerStorageSet;
		List<int> list = new List<int>();
		foreach (InfrastructureDefine.IInfrRoadData value in RoadDataMap.Values)
		{
			if ((int)value.Status == 1 && !serverStorageSet.Has(value.RoadId))
			{
				list.Add(value.RoadId);
			}
		}
		return list;
	}

	public void SetUnlockRoadMarkPlaySeq(int roadId)
	{
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.InfrRoadMarkUnlockRecord, (EClientStorageSystemIdType)103);
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)103) as ServerStorageSet).Add(roadId);
	}

	public bool GetRoadMaterialEnough(int roadId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable roadConfigById = InfrastructureConfig.Instance.GetRoadConfigById(roadId);
		InventoryModel instance = InventoryModel.Instance;
		InfrRoadBuild value = roadConfigById.Value;
		foreach (KeyValuePair<int, int> item in value.Requirement())
		{
			if (instance.GetItemCountByConfigId(item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetCompleteRoadIds()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		foreach (int key in RoadDataMap.Keys)
		{
			if ((int)RoadDataMap[key].Status == 2)
			{
				list.Add(key);
			}
		}
		return list;
	}

	public void SetFireData(InfrFirePb data)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		FireExpInner = MathUtils.Instance.LongToBigInt(data.FireExp);
		FireLevelInner = data.FireLevel;
		FireLevelReachTimeInner = MathUtils.Instance.LongToBigInt(data.FireLevelReachTime);
		FireStatusInner = data.FireStatus;
		EventSystem.Instance.Emit(EEventName.InfrastructureFireDataUpdate);
	}

	public void AddFireLevel(InfrFireAddNotify data)
	{
		SetFireData(data.FireInfo);
	}

	public void SetFireShopCoinData(FireShopCoinNotify data)
	{
		MoneyCountInner = MathUtils.Instance.LongToBigInt(data.MoneyCount);
		MoneyHistorySpentInner = MathUtils.Instance.LongToBigInt(data.MoneyHistorySpent);
	}

	public void SetLibraryData(InfrLibraryPb data)
	{
		SetArchiveTaskData((IReadOnlyList<InfrTaskPb>)data.ArchiveTasks);
		SetPhoneTaskData((IReadOnlyList<InfrTaskPb>)data.PhoneTasks);
		int[] array = new int[data.UnreadArchives.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = data.UnreadArchives[i];
		}
		SetUnreadArchives(array);
	}

	public void SetArchiveTaskData(IReadOnlyList<InfrTaskPb> data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		LibraryTaskDataMap.Clear();
		foreach (InfrTaskPb datum in data)
		{
			LibraryTaskDataMap[datum.TaskId] = new InfrastructureDefine.InfrLibraryTaskData
			{
				TaskId = datum.TaskId,
				Target = datum.Target,
				Status = datum.Status
			};
		}
		EventSystem.Instance.Emit(EEventName.InfrastructureArchiveTaskUpdate);
	}

	public void SetPhoneTaskData(IReadOnlyList<InfrTaskPb> data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		PhoneTaskDataMap.Clear();
		foreach (InfrTaskPb datum in data)
		{
			PhoneTaskDataMap[datum.TaskId] = new InfrastructureDefine.InfrLibraryTaskData
			{
				TaskId = datum.TaskId,
				Target = datum.Target,
				Status = datum.Status
			};
		}
		EventSystem.Instance.Emit(EEventName.InfrastructurePhoneTaskUpdate);
	}

	public void SetUnreadArchives(int[] data)
	{
		UnreadArchives = new List<int>(data);
	}

	public void SetLibraryTaskData(InfrLibraryTaskUpdateNotify data)
	{
		SetArchiveTaskData((IReadOnlyList<InfrTaskPb>)data.ArchiveTasks);
		SetPhoneTaskData((IReadOnlyList<InfrTaskPb>)data.PhoneTasks);
	}

	public InfrastructureDefine.IInfrLibraryTaskData? GetLibraryTaskDataByTaskId(int taskId)
	{
		LibraryTaskDataMap.TryGetValue(taskId, out InfrastructureDefine.IInfrLibraryTaskData value);
		return value;
	}

	public List<InfrastructureDefine.IInfrLibraryTaskData> GetLibraryTaskDataByTaskState(InfrTaskStatusPb taskState)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<InfrastructureDefine.IInfrLibraryTaskData> list = new List<InfrastructureDefine.IInfrLibraryTaskData>();
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in LibraryTaskDataMap.Values)
		{
			if (value.Status == taskState)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<InfrastructureDefine.IInfrLibraryTaskData> GetLibraryTaskData()
	{
		List<InfrastructureDefine.IInfrLibraryTaskData> list = new List<InfrastructureDefine.IInfrLibraryTaskData>();
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in LibraryTaskDataMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public InfrastructureDefine.IInfrLibraryTaskData? GetPhoneTaskDataByTaskId(int taskId)
	{
		PhoneTaskDataMap.TryGetValue(taskId, out InfrastructureDefine.IInfrLibraryTaskData value);
		return value;
	}

	public List<InfrastructureDefine.IInfrLibraryTaskData> GetPhoneTaskDataByTaskState(InfrTaskStatusPb taskState)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<InfrastructureDefine.IInfrLibraryTaskData> list = new List<InfrastructureDefine.IInfrLibraryTaskData>();
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in PhoneTaskDataMap.Values)
		{
			if (value.Status == taskState)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<InfrastructureDefine.IInfrLibraryTaskData> GetPhoneTaskData()
	{
		List<InfrastructureDefine.IInfrLibraryTaskData> list = new List<InfrastructureDefine.IInfrLibraryTaskData>();
		foreach (InfrastructureDefine.IInfrLibraryTaskData value in PhoneTaskDataMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<PayShopGoods> GetShopDataList(int level, bool isSort = true)
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.InfrFireShop, level, isSort);
		if (PayShopModel.Instance.ReadShopItemCheckFlag(PayShopDefine.EPayShopTabType.InfrFireShop))
		{
			EventSystem.Instance.Emit(EEventName.InfrastructureFireShopRefresh);
		}
		return payShopTabData;
	}

	public int GetAllShopCurrencyNum()
	{
		PayShopGoods[] array = NoLinq.SelectManyToArray<InfrLevel, PayShopGoods>((IEnumerable<InfrLevel>)InfrastructureConfig.Instance.GetAllLevelConfigs(), (Func<InfrLevel, IEnumerable<PayShopGoods>>)((InfrLevel level) => (level.Level <= 1) ? ((IEnumerable<PayShopGoods>)Array.Empty<PayShopGoods>()) : ((IEnumerable<PayShopGoods>)GetShopDataList(level.Level, isSort: false))));
		int num = 0;
		PayShopGoods[] array2 = array;
		foreach (PayShopGoods payShopGoods in array2)
		{
			IPriceData priceData = payShopGoods.GetPriceData();
			if (priceData.CurrencyId == 80700004)
			{
				num += priceData.NowPrice * payShopGoods.GetGoodsData().BuyLimit;
			}
		}
		return num;
	}

	public void SetActivityData(InfrastructureActivityData activityData)
	{
		ActivityData = activityData;
	}

	public InfrastructureActivityData? GetActivityData()
	{
		if (ActivityData == null)
		{
			Log.Instance.Error((ELogModule)302, (ELogAuthor)87, "InfrastructureActivityData is undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return ActivityData;
	}

	public int GetOpenShopId()
	{
		return 219;
	}

	public void UpdateActivityTaskData(InfrThemeActivityTaskDataUpdateNotify data)
	{
		ActivityData?.UpdateActivityTaskData(data.ActivityTask);
		if (ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	public IActivityRewardViewData GetScoreRewardData()
	{
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage>
			{
				GetCollectionRewardViewData(),
				GetRoleMessageViewData()
			},
			Source = EActivityRewardSource.Infrastructure,
			TitleTextId = "PrefabTextItem_1336900617_Text"
		};
	}

	private IActivityRewardDataPage GetCollectionRewardViewData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (InfrArchiveTask infrArchiveTask in InfrastructureConfig.Instance.GetInfrArchiveTaskList())
		{
			InfrArchiveTask current = infrArchiveTask;
			InfrastructureDefine.IInfrLibraryTaskData? libraryTaskDataByTaskId = GetLibraryTaskDataByTaskId(current.TaskId);
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(current.TaskReward);
			InfrTaskStatusPb val = (InfrTaskStatusPb)((libraryTaskDataByTaskId != null) ? ((int)libraryTaskDataByTaskId.Status) : 0);
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.Id = current.TaskId;
			activityRewardData.NameText = "";
			activityRewardData.NameTextId = "BuildArchives_GeneralTask";
			activityRewardData.NameTextArgs = new string[1] { current.Target.ToString() };
			activityRewardData.RewardList = dropPackagePreviewItemList.ToArray();
			activityRewardData.RewardState = InfrastructureDefine.infrTaskStateToRewardStateResolver[val];
			activityRewardData.RewardButtonTextId = InfrastructureDefine.infrTaskStateToRewardText[val];
			activityRewardData.RewardButtonRedDot = (int)val == 2;
			activityRewardData.ClickFunction = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InfrastructureController.Instance.RequestInfrastructureArchiveTaskReward());
			};
			ActivityRewardData item = activityRewardData;
			list.Add(item);
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("BuildRoadFile_RecordsPage", (string)null);
		return new ActivityRewardDataPage
		{
			TabName = localTextNew,
			DataList = list
		};
	}

	private IActivityRewardDataPage GetRoleMessageViewData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (InfrPhoneTask infrPhoneTask in InfrastructureConfig.Instance.GetInfrPhoneTaskList())
		{
			InfrPhoneTask current = infrPhoneTask;
			InfrastructureDefine.IInfrLibraryTaskData? phoneTaskDataByTaskId = GetPhoneTaskDataByTaskId(current.TaskId);
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(current.TaskReward);
			InfrTaskStatusPb val = (InfrTaskStatusPb)((phoneTaskDataByTaskId != null) ? ((int)phoneTaskDataByTaskId.Status) : 0);
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.Id = current.TaskId;
			activityRewardData.NameText = "";
			activityRewardData.NameTextId = "BuildArchives_GeneralCommunication";
			activityRewardData.NameTextArgs = new string[1] { current.Target.ToString() };
			activityRewardData.RewardList = dropPackagePreviewItemList.ToArray();
			activityRewardData.RewardState = InfrastructureDefine.infrTaskStateToRewardStateResolver[val];
			activityRewardData.RewardButtonTextId = InfrastructureDefine.infrTaskStateToRewardText[val];
			activityRewardData.RewardButtonRedDot = (int)val == 2;
			activityRewardData.ClickFunction = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InfrastructureController.Instance.RequestInfrastructurePhoneTaskReward());
			};
			ActivityRewardData item = activityRewardData;
			list.Add(item);
		}
		return new ActivityRewardDataPage
		{
			TabName = ConfigMultiTextLang.GetLocalTextNew("BuildRoadFile_MessagePage", (string)null),
			DataList = list
		};
	}

	public bool GetArchiveRedDot()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		IReadOnlyList<InfrArchiveTask> infrArchiveTaskList = InfrastructureConfig.Instance.GetInfrArchiveTaskList();
		IReadOnlyList<InfrPhoneTask> infrPhoneTaskList = InfrastructureConfig.Instance.GetInfrPhoneTaskList();
		bool flag = false;
		foreach (InfrArchiveTask item in infrArchiveTaskList)
		{
			InfrArchiveTask current = item;
			InfrastructureDefine.IInfrLibraryTaskData? libraryTaskDataByTaskId = GetLibraryTaskDataByTaskId(current.TaskId);
			if (libraryTaskDataByTaskId != null && (int)libraryTaskDataByTaskId.Status == 1)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		foreach (InfrPhoneTask item2 in infrPhoneTaskList)
		{
			InfrPhoneTask current2 = item2;
			InfrastructureDefine.IInfrLibraryTaskData? phoneTaskDataByTaskId = GetPhoneTaskDataByTaskId(current2.TaskId);
			if (phoneTaskDataByTaskId != null && (int)phoneTaskDataByTaskId.Status == 1)
			{
				flag2 = true;
				break;
			}
		}
		return flag | flag2;
	}

	public int GetCurrentQuestId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfigById = InfrastructureConfig.Instance.GetLevelConfigById(FireLevel);
		InfrLevel value = levelConfigById.Value;
		if (value.QuestIdsLength == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			value = levelConfigById.Value;
			if (num3 >= value.QuestIdsLength)
			{
				break;
			}
			value = levelConfigById.Value;
			int questId = value.QuestIds(num2);
			Quest quest = QuestNewModel.Instance.GetQuest(questId);
			if (quest != null && quest.CanShowInUiPanel())
			{
				num = num2;
				break;
			}
			num2++;
		}
		value = levelConfigById.Value;
		return value.QuestIds(num);
	}

	public InfrastructureLoadingPanel CreateLoadingPanel()
	{
		if (LoadingPanel != null)
		{
			DestroyLoadingPanel();
			Log.Instance.Error((ELogModule)302, (ELogAuthor)87, "LoadingPanel is not undefined", default(ReadOnlySpan<(string, object)>));
		}
		LoadingPanel = new InfrastructureLoadingPanel();
		return LoadingPanel;
	}

	public void CloseLoadingPanel()
	{
		LoadingPanel?.CloseSelf();
	}

	public void DestroyLoadingPanel()
	{
		LoadingPanel?.Destroy();
		LoadingPanel = null;
	}

	public static InfrastructureModel GetOrCreateInstance()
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
		_Instance = new InfrastructureModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfrastructureModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
