using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class ActivityRecommendModel : ModelBase
{
	private struct RecommendFallbackData
	{
		public long BeginShowTime;

		public long BeginOpenTime;
	}

	private struct PreOpenItem
	{
		public int Id;

		public int Sort;

		public long PreOpenTime;
	}

	private class RecommendBuckets
	{
		public readonly List<ActivityRecommend> ActivityCurrentUnFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> DailyUnFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> WeeklyUnFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> PeriodUnFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> ActivityCurrentFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> DailyFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> WeeklyFinishedList = new List<ActivityRecommend>();

		public readonly List<ActivityRecommend> PeriodFinishedList = new List<ActivityRecommend>();

		public readonly List<PreOpenItem> PreOpenList = new List<PreOpenItem>();
	}

	private const int PERIOD_FILTER_TAB_TYPE = 3;

	public int CurrentGroupId;

	public int LatestBranch;

	private IReadOnlyList<int> BranchOneMainLineQuestList = new List<int>();

	private IReadOnlyList<int> BranchTwoMainLineQuestList = new List<int>();

	private IReadOnlyList<int> BranchThreeMainLineQuestList = new List<int>();

	private readonly Dictionary<int, RecommendFallbackData> RecommendFallbackMap = new Dictionary<int, RecommendFallbackData>();

	private long RedDotStartTimeLatest;

	private static ActivityRecommendModel? _Instance;

	public static ActivityRecommendModel Instance => _Instance;

	protected override bool OnInit()
	{
		CurrentGroupId = ActivityRecommendConfig.Instance?.GetCurrentGroupId() ?? 0;
		LatestBranch = ConfigCommonParamById.GetIntConfig("LatestBranch").GetValueOrDefault();
		BranchOneMainLineQuestList = ConfigCommonParamById.GetIntArrayConfig("BranchOneMainQuest") ?? new List<int>();
		BranchTwoMainLineQuestList = ConfigCommonParamById.GetIntArrayConfig("BranchTwoMainQuest") ?? new List<int>();
		BranchThreeMainLineQuestList = ConfigCommonParamById.GetIntArrayConfig("BranchThreeMainQuest") ?? new List<int>();
		return true;
	}

	protected override bool OnClear()
	{
		CurrentGroupId = 0;
		LatestBranch = 0;
		BranchOneMainLineQuestList = new List<int>();
		BranchTwoMainLineQuestList = new List<int>();
		BranchThreeMainLineQuestList = new List<int>();
		RecommendFallbackMap.Clear();
		RedDotStartTimeLatest = 0L;
		return true;
	}

	public void SetRecommendFallback(IReadOnlyList<ActivityRecommendOnePb> list)
	{
		RecommendFallbackMap.Clear();
		foreach (ActivityRecommendOnePb item in list)
		{
			int activityId = item.ActivityId;
			if (activityId != 0)
			{
				RecommendFallbackMap[activityId] = new RecommendFallbackData
				{
					BeginShowTime = item.BeginShowTime,
					BeginOpenTime = item.BeginOpenTime
				};
			}
		}
	}

	public void SetRedDotStartTimeLatest(long time)
	{
		RedDotStartTimeLatest = time;
	}

	public bool IsPeriodActivity(int activityId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData? activityBaseData = ActivityModel.Instance?.GetActivityById(activityId);
		int? num;
		Activity valueOrDefault;
		if (activityBaseData == null)
		{
			num = null;
		}
		else
		{
			ref Nullable localConfig = ref activityBaseData.LocalConfig;
			if (!localConfig.HasValue)
			{
				num = null;
			}
			else
			{
				valueOrDefault = localConfig.GetValueOrDefault();
				num = valueOrDefault.FilterTabType;
			}
		}
		int? num2 = num;
		int valueOrDefault2;
		if (!num2.HasValue)
		{
			ActivityConfig instance = ActivityConfig.Instance;
			int? num3;
			if (instance == null)
			{
				num3 = null;
			}
			else
			{
				Nullable activityConfig = instance.GetActivityConfig(activityId);
				if (!activityConfig.HasValue)
				{
					num3 = null;
				}
				else
				{
					valueOrDefault = activityConfig.GetValueOrDefault();
					num3 = valueOrDefault.FilterTabType;
				}
			}
			int? num4 = num3;
			valueOrDefault2 = num4.GetValueOrDefault();
		}
		else
		{
			valueOrDefault2 = num2.GetValueOrDefault();
		}
		return valueOrDefault2 == 3;
	}

	public long? GetActivityPreOpenTime(int activityId)
	{
		if (ActivityModel.Instance?.GetActivityById(activityId) != null)
		{
			return null;
		}
		if (!RecommendFallbackMap.TryGetValue(activityId, out var value))
		{
			return null;
		}
		if ((double)value.BeginShowTime <= TimeUtil.Instance.GetServerTime())
		{
			return null;
		}
		return value.BeginOpenTime;
	}

	public List<int> GetRecommendDataList()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		ActivityRecommendConfig instance = ActivityRecommendConfig.Instance;
		if (instance == null)
		{
			return new List<int>();
		}
		IReadOnlyList<ActivityRecommend> recommendListByGroup = instance.GetRecommendListByGroup(CurrentGroupId);
		RecommendBuckets recommendBuckets = new RecommendBuckets();
		foreach (ActivityRecommend item in recommendListByGroup)
		{
			ClassifyRecommend(item, recommendBuckets);
		}
		List<ActivityRecommend> activityCurrentUnFinishedList = recommendBuckets.ActivityCurrentUnFinishedList;
		List<ActivityRecommend> dailyUnFinishedList = recommendBuckets.DailyUnFinishedList;
		List<ActivityRecommend> weeklyUnFinishedList = recommendBuckets.WeeklyUnFinishedList;
		List<ActivityRecommend> periodUnFinishedList = recommendBuckets.PeriodUnFinishedList;
		List<ActivityRecommend> activityCurrentFinishedList = recommendBuckets.ActivityCurrentFinishedList;
		List<ActivityRecommend> dailyFinishedList = recommendBuckets.DailyFinishedList;
		List<ActivityRecommend> weeklyFinishedList = recommendBuckets.WeeklyFinishedList;
		List<ActivityRecommend> periodFinishedList = recommendBuckets.PeriodFinishedList;
		List<PreOpenItem> preOpenList = recommendBuckets.PreOpenList;
		activityCurrentUnFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		dailyUnFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		weeklyUnFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		periodUnFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		activityCurrentFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		dailyFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		weeklyFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		periodFinishedList.Sort((ActivityRecommend a, ActivityRecommend b) => a.Sort - b.Sort);
		preOpenList.Sort((PreOpenItem a, PreOpenItem b) => (a.PreOpenTime != b.PreOpenTime) ? a.PreOpenTime.CompareTo(b.PreOpenTime) : (a.Sort - b.Sort));
		List<int> list = new List<int>();
		foreach (ActivityRecommend item2 in activityCurrentUnFinishedList)
		{
			ActivityRecommend current2 = item2;
			list.Add(current2.Id);
		}
		foreach (ActivityRecommend item3 in dailyUnFinishedList)
		{
			ActivityRecommend current3 = item3;
			list.Add(current3.Id);
		}
		foreach (ActivityRecommend item4 in weeklyUnFinishedList)
		{
			ActivityRecommend current4 = item4;
			list.Add(current4.Id);
		}
		foreach (ActivityRecommend item5 in periodUnFinishedList)
		{
			ActivityRecommend current5 = item5;
			list.Add(current5.Id);
		}
		List<ActivityRecommend> list2 = new List<ActivityRecommend>(instance.GetRecommendByType(EActivityRecommendType.Area));
		list2.Sort((ActivityRecommend a, ActivityRecommend b) =>
		{
			if (a.Sort != b.Sort)
			{
				return a.Sort - b.Sort;
			}
			ExploreAreaData? exploreAreaData2 = ExploreProgressModel.Instance.GetExploreAreaData(a.JumpParam);
			ExploreAreaData exploreAreaData3 = ExploreProgressModel.Instance.GetExploreAreaData(b.JumpParam);
			return (exploreAreaData2?.GetProgress() ?? 0) - (exploreAreaData3?.GetProgress() ?? 0);
		});
		Nullable val = null;
		foreach (ActivityRecommend item6 in list2)
		{
			ActivityRecommend current6 = item6;
			ExploreAreaData? exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(current6.JumpParam);
			if (exploreAreaData == null || !exploreAreaData.IsReachMaxProgress)
			{
				val = current6;
				break;
			}
		}
		if (val.HasValue)
		{
			ActivityRecommend value = val.Value;
			list.Add(value.Id);
		}
		foreach (PreOpenItem item7 in preOpenList)
		{
			list.Add(item7.Id);
		}
		foreach (ActivityRecommend item8 in activityCurrentFinishedList)
		{
			ActivityRecommend current7 = item8;
			list.Add(current7.Id);
		}
		foreach (ActivityRecommend item9 in dailyFinishedList)
		{
			ActivityRecommend current8 = item9;
			list.Add(current8.Id);
		}
		foreach (ActivityRecommend item10 in weeklyFinishedList)
		{
			ActivityRecommend current9 = item10;
			list.Add(current9.Id);
		}
		foreach (ActivityRecommend item11 in periodFinishedList)
		{
			ActivityRecommend current10 = item11;
			list.Add(current10.Id);
		}
		return list;
	}

	private void ClassifyRecommend(ActivityRecommend recommend, RecommendBuckets buckets)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		switch ((EActivityRecommendType)recommend.Type)
		{
		case EActivityRecommendType.DailyActivity:
			ClassifyDailyActivity(recommend, buckets);
			break;
		case EActivityRecommendType.WeeklyChallenge:
			ClassifyWeeklyChallenge(recommend, buckets);
			break;
		case EActivityRecommendType.TimeLimitActivity:
		case EActivityRecommendType.NormalActivity:
			ClassifyActivity(recommend, buckets);
			break;
		case EActivityRecommendType.Area:
			break;
		}
	}

	private void ClassifyDailyActivity(ActivityRecommend recommend, RecommendBuckets buckets)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (FunctionModel.Instance.IsOpen(EFunctionType.DailyActivity))
		{
			DailyActivityModel instance = DailyActivityModel.Instance;
			((instance != null && instance.CheckIsFinish()) ? buckets.DailyFinishedList : buckets.DailyUnFinishedList).Add(recommend);
		}
	}

	private void ClassifyWeeklyChallenge(ActivityRecommend recommend, RecommendBuckets buckets)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge);
		int num = WeeklyChallengeModel.Instance?.WeeklyConfigId ?? 0;
		if (flag && num != 0)
		{
			WeeklyChallengeModel instance = WeeklyChallengeModel.Instance;
			((instance != null && instance.CheckIsFinish()) ? buckets.WeeklyFinishedList : buckets.WeeklyUnFinishedList).Add(recommend);
		}
	}

	private void ClassifyActivity(ActivityRecommend recommend, RecommendBuckets buckets)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(recommend.JumpParam);
		if (activityById != null && activityById.CheckIfInShowTime())
		{
			bool finishShowState = activityById.FinishShowState;
			if (IsPeriodActivity(recommend.JumpParam))
			{
				(finishShowState ? buckets.PeriodFinishedList : buckets.PeriodUnFinishedList).Add(recommend);
			}
			else
			{
				(finishShowState ? buckets.ActivityCurrentFinishedList : buckets.ActivityCurrentUnFinishedList).Add(recommend);
			}
			return;
		}
		long? activityPreOpenTime = GetActivityPreOpenTime(recommend.JumpParam);
		if (activityPreOpenTime.HasValue)
		{
			buckets.PreOpenList.Add(new PreOpenItem
			{
				Id = recommend.Id,
				Sort = recommend.Sort,
				PreOpenTime = activityPreOpenTime.Value
			});
		}
	}

	public int GetCurrentMainLineQuest()
	{
		List<Quest> questsByType = QuestNewModel.Instance.GetQuestsByType(1);
		if (questsByType.Count > 0)
		{
			int result = 0;
			int num = 0;
			int num2 = 0;
			foreach (Quest item in questsByType)
			{
				bool flag = ContainsQuestId(BranchOneMainLineQuestList, item.Id);
				bool flag2 = ContainsQuestId(BranchTwoMainLineQuestList, item.Id);
				bool flag3 = ContainsQuestId(BranchThreeMainLineQuestList, item.Id);
				if (!flag && !flag2 && !flag3)
				{
					return item.Id;
				}
				if (flag3)
				{
					num2 = item.Id;
				}
				if (flag2)
				{
					num = item.Id;
				}
				if (flag)
				{
					result = item.Id;
				}
			}
			if (num2 > 0)
			{
				return num2;
			}
			if (num > 0)
			{
				return num;
			}
			return result;
		}
		return 0;
	}

	public ERegressBranchNumber GetCurrentMainLineBranch()
	{
		List<Quest> questsByType = QuestNewModel.Instance.GetQuestsByType(1);
		if (questsByType.Count > 0)
		{
			List<int> list = new List<int>();
			foreach (Quest item in questsByType)
			{
				list.Add(item.Id);
			}
			return GetBranchByQuestIds(list);
		}
		return GetBranchByQuestIds(QuestNewModel.Instance.FinishedMainQuests);
	}

	private static bool ContainsQuestId(IReadOnlyList<int> questIdList, int questId)
	{
		for (int i = 0; i < questIdList.Count; i++)
		{
			if (questIdList[i] == questId)
			{
				return true;
			}
		}
		return false;
	}

	private ERegressBranchNumber GetBranchByQuestIds(IReadOnlyList<int> questIds)
	{
		ERegressBranchNumber eRegressBranchNumber = ERegressBranchNumber.BranchOne;
		foreach (int questId in questIds)
		{
			if (ContainsQuestId(BranchOneMainLineQuestList, questId))
			{
				continue;
			}
			if (ContainsQuestId(BranchTwoMainLineQuestList, questId))
			{
				if (eRegressBranchNumber < ERegressBranchNumber.BranchTwo)
				{
					eRegressBranchNumber = ERegressBranchNumber.BranchTwo;
				}
				continue;
			}
			if (ContainsQuestId(BranchThreeMainLineQuestList, questId))
			{
				if (eRegressBranchNumber < ERegressBranchNumber.BranchThree)
				{
					eRegressBranchNumber = ERegressBranchNumber.BranchThree;
				}
				continue;
			}
			return (ERegressBranchNumber)LatestBranch;
		}
		return eRegressBranchNumber;
	}

	public List<TItem> GetDropPreviewRewardItemListForPreview(int dropId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		List<TItem> list = new List<TItem>();
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		if (dictionary != null && dictionary.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				list.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
			}
			return list;
		}
		Log.Instance.Error((ELogModule)242, (ELogAuthor)96, "活动推荐->掉落包预览道具不存在", new ReadOnlySpan<(string, object)>(("dropId", (object)dropId)));
		return list;
	}

	public bool IsEntryFirstClickRedDotShow()
	{
		long valueOrDefault = ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)59) as ServerStorageLong)?.Get()).GetValueOrDefault();
		long redDotStartTimeLatest = RedDotStartTimeLatest;
		if (valueOrDefault != redDotStartTimeLatest)
		{
			return redDotStartTimeLatest > 0;
		}
		return false;
	}

	public void MarkEntryFirstClickRead()
	{
		if (RedDotStartTimeLatest > 0)
		{
			ServerStorageLong serverStorageLong = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)59) as ServerStorageLong;
			if (serverStorageLong?.Get() != RedDotStartTimeLatest)
			{
				serverStorageLong?.Set(RedDotStartTimeLatest);
			}
		}
	}

	public static ActivityRecommendModel GetOrCreateInstance()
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
		_Instance = new ActivityRecommendModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRecommendModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
