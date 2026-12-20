using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;

[Model(0)]
public class ActivityModel : ModelBase
{
	private readonly Dictionary<int, ActivityBpData> BpDataMap = new Dictionary<int, ActivityBpData>();

	private const int ActivityRequestRandomDelaySeconds = 10;

	private readonly Dictionary<int, ActivityBaseData> ActivityMap = new Dictionary<int, ActivityBaseData>();

	private readonly List<int> CurrentActivityIds = new List<int>();

	private readonly ActivityCache ActivityCache = new ActivityCache();

	private readonly HashSet<long> ActivityTimeStampSet = new HashSet<long>();

	private readonly Dictionary<long, TimerHandle> ActivityTimeStampHandleMap = new Dictionary<long, TimerHandle>();

	private string ActivityForeverTimeText = "";

	private string ActivityCloseText = "";

	private string ActivityCdTimeText = "";

	private string ActivityRemainTimeText = "";

	private string ActivityRemainingTimeReward = "";

	private int ActivityPermanentFilterId = 999;

	private bool DebugPermanentFilterVisible;

	private readonly Dictionary<int, ActivityBaseData> CurrentShowingActivitiesMap = new Dictionary<int, ActivityBaseData>();

	private readonly HashSet<int> CurrentRemoveActivities = new HashSet<int>();

	private readonly HashSet<int> CurrentAddActivities = new HashSet<int>();

	private readonly HashSet<int> InLimitTimeActivities = new HashSet<int>();

	private readonly HashSet<int> CurrentLimitEndActivities = new HashSet<int>();

	private readonly Dictionary<int, IActivityLevelFunc> ActivityLevelFuncMap = new Dictionary<int, IActivityLevelFunc>();

	private bool ForceHideActivityTimeTextFlag;

	private bool DebugFilterMode;

	private List<int> DebugFilterShowActivityIds = new List<int>();

	private static ActivityModel? _Instance;

	public static ActivityModel Instance => _Instance;

	public ActivityBpData? GetBpData(int activityId)
	{
		if (!BpDataMap.TryGetValue(activityId, out ActivityBpData value))
		{
			return null;
		}
		return value;
	}

	public void SetBpData(int activityId, ActivityBpInfo? bpInfo, IEnumerable<ConditionTask>? tasks)
	{
		if (activityId > 0)
		{
			SetBpDataInternal(activityId, ActivityBpData.Create(activityId, bpInfo, tasks));
		}
	}

	public void ClearBpData(int activityId)
	{
		if (BpDataMap.Remove(activityId))
		{
			NotifyBpDataChanged(activityId);
		}
	}

	internal void ApplyBpInfo(ActivityBpInfo bpInfo)
	{
		int activityId = bpInfo.ActivityId;
		if (activityId <= 0)
		{
			return;
		}
		ActivityBpData orEmptyBpData = GetOrEmptyBpData(activityId);
		ActivityBpData activityBpData = orEmptyBpData.WithBp(bpInfo);
		if (orEmptyBpData.Bp != null && activityBpData.Bp != null && orEmptyBpData.Bp.HasSameData(activityBpData.Bp))
		{
			if (IsBpMaxLevel(activityId, activityBpData.Bp))
			{
				EventSystem.Instance.Emit(EEventName.ActivityBpExpOverflow, activityId);
			}
		}
		else
		{
			SetBpDataInternal(activityId, activityBpData);
		}
	}

	private static bool IsBpMaxLevel(int activityId, ActivityBpSnapshot bp)
	{
		if (bp.NextNeedExp > 0)
		{
			return false;
		}
		IReadOnlyList<ActivityBpLevelConfig> readOnlyList = ActivityBpConfig.Instance.GetActivity(activityId)?.BpLevels;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (ActivityBpLevelConfig item in readOnlyList)
		{
			num = Math.Max(num, item.Level);
		}
		return bp.BpLevel >= num;
	}

	internal void ApplyBpTasks(int activityId, IEnumerable<ConditionTask> tasks)
	{
		if (activityId > 0)
		{
			SetBpDataInternal(activityId, GetOrEmptyBpData(activityId).WithTasks(tasks));
		}
	}

	internal void ApplyBpTaskUpdates(int activityId, IEnumerable<ConditionTask> updates)
	{
		if (activityId > 0)
		{
			SetBpDataInternal(activityId, GetOrEmptyBpData(activityId).WithTaskUpdates(updates));
		}
	}

	internal void MarkBpTaken(int activityId, IEnumerable<int> commonLevels, IEnumerable<int> limitLevels)
	{
		if (BpDataMap.TryGetValue(activityId, out ActivityBpData value))
		{
			SetBpDataInternal(activityId, value.WithBpTaken(commonLevels, limitLevels));
		}
	}

	internal void NotifyBpDataChanged(int activityId)
	{
		EventSystem.Instance.Emit(EEventName.ActivityBpDataChanged, activityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	private ActivityBpData GetOrEmptyBpData(int activityId)
	{
		if (!BpDataMap.TryGetValue(activityId, out ActivityBpData value))
		{
			return ActivityBpData.Empty(activityId);
		}
		return value;
	}

	private void SetBpDataInternal(int activityId, ActivityBpData data)
	{
		BpDataMap.TryGetValue(activityId, out ActivityBpData value);
		if (value != data)
		{
			BpDataMap[activityId] = data;
			NotifyBpDataChanged(activityId);
			int? num = value?.Bp?.BpLevel;
			int? num2 = data.Bp?.BpLevel;
			if (num.HasValue && num2.HasValue && num2.Value > num.Value)
			{
				EventSystem.Instance.Emit(EEventName.ActivityBpLevelUp, activityId, num2.Value);
			}
		}
	}

	private void ClearAllBpData()
	{
		BpDataMap.Clear();
	}

	public bool IsBpLimitRewardOpen(int activityId)
	{
		return GetActivityById(activityId)?.CheckIfInLimitTime() ?? false;
	}

	public bool IsBpLevelTaken(int activityId, int level, ActivityBpTargetRewardType type)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return GetBpData(activityId)?.Bp?.IsTaken(level, type) == true;
	}

	public bool IsBpLevelClaimable(int activityId, ActivityBpLevelConfig level, int bpLevel, bool showLimited)
	{
		if (bpLevel < level.Level)
		{
			return false;
		}
		if (level.PaidDropId <= 0 || IsBpLevelTaken(activityId, level.Level, (ActivityBpTargetRewardType)0))
		{
			if (showLimited && level.LimitDropId > 0)
			{
				return !IsBpLevelTaken(activityId, level.Level, (ActivityBpTargetRewardType)1);
			}
			return false;
		}
		return true;
	}

	public bool HasClaimableBpReward(int activityId)
	{
		int? num = GetBpData(activityId)?.Bp?.BpLevel;
		ActivityBpRewardConfig activity = ActivityBpConfig.Instance.GetActivity(activityId);
		if (!num.HasValue || activity == null)
		{
			return false;
		}
		bool showLimited = IsBpLimitRewardOpen(activityId);
		foreach (ActivityBpLevelConfig bpLevel in activity.BpLevels)
		{
			if (IsBpLevelClaimable(activityId, bpLevel, num.Value, showLimited))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetClaimableBpTaskIds(int activityId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		ActivityBpData bpData = GetBpData(activityId);
		if (bpData == null)
		{
			return list;
		}
		foreach (ActivityBpTaskSnapshot task in bpData.Tasks)
		{
			if ((int)task.Status == 1)
			{
				list.Add(task.Id);
			}
		}
		return list;
	}

	public bool HasClaimableBpTask(int activityId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		ActivityBpData bpData = GetBpData(activityId);
		if (bpData == null)
		{
			return false;
		}
		foreach (ActivityBpTaskSnapshot task in bpData.Tasks)
		{
			if ((int)task.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasBpRedDot(int activityId)
	{
		if (!HasClaimableBpTask(activityId))
		{
			return HasClaimableBpReward(activityId);
		}
		return true;
	}

	protected override bool OnInit()
	{
		InitActivityLevelFuncMap();
		InitLangText();
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnLanguageChange);
		return true;
	}

	protected override bool OnClear()
	{
		foreach (TimerHandle value in ActivityTimeStampHandleMap.Values)
		{
			TimerSystem.RealTimeInstance.Remove(value);
		}
		ActivityTimeStampHandleMap.Clear();
		ActivityTimeStampSet.Clear();
		InLimitTimeActivities.Clear();
		foreach (ActivityBaseData value2 in ActivityMap.Values)
		{
			value2.UnRegisterEvents();
		}
		ClearAllBpData();
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnLanguageChange));
		return true;
	}

	public void InitCache()
	{
		ActivityCache.InitData();
	}

	private void InitLangText()
	{
		if (StringUtils.IsEmpty(ActivityForeverTimeText))
		{
			ActivityForeverTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityForeverTip", (string)null);
		}
		if (StringUtils.IsEmpty(ActivityCloseText))
		{
			string textContentIdById = TextConfig.Instance.GetTextContentIdById("ActiveClose");
			ActivityCloseText = ConfigMultiTextLang.GetLocalTextNew(textContentIdById, (string)null);
		}
		if (StringUtils.IsEmpty(ActivityCdTimeText))
		{
			ActivityCdTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityClosePanelTime", (string)null);
		}
		if (StringUtils.IsEmpty(ActivityRemainTimeText))
		{
			ActivityRemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		}
		if (StringUtils.IsEmpty(ActivityRemainingTimeReward))
		{
			ActivityRemainingTimeReward = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime_Reward_Text", (string)null);
		}
	}

	protected void OnLanguageChange(string s, string s1)
	{
		ActivityForeverTimeText = "";
		ActivityCloseText = "";
		ActivityCdTimeText = "";
		ActivityRemainTimeText = "";
		ActivityRemainingTimeReward = "";
		InitLangText();
	}

	public void OnReceiveMessageData(IReadOnlyList<ActivityData> data)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected I4, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected I4, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected I4, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected I4, but got Unknown
		foreach (KeyValuePair<int, ActivityBaseData> item in ActivityMap)
		{
			item.Value.ForceClose();
		}
		foreach (ActivityData datum in data)
		{
			if (ActivityManager.GetActivityController(datum.Type) != null)
			{
				try
				{
					ActivityBaseData orCreateActivity = GetOrCreateActivity(datum);
					orCreateActivity?.Phrase(datum);
					TrySetLimitEndTimeCheck(orCreateActivity);
				}
				catch (Exception ex)
				{
					OpenActivityErrorConfirmBox(datum.Id, (int)datum.Type);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("id", datum.Id);
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)202, (ELogAuthor)38, "[Activity]Phrase执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			else
			{
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)28, "尚未实现活动", new ReadOnlySpan<(string, object)>(("type", (object)datum.Type)));
			}
		}
		ReportFinishSinkLog(data);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (ActivityData datum2 in data)
		{
			if (!dictionary.ContainsKey((int)datum2.Type))
			{
				dictionary[(int)datum2.Type] = new List<int>();
			}
			dictionary[(int)datum2.Type].Add(datum2.Id);
		}
		foreach (KeyValuePair<int, List<int>> item2 in dictionary)
		{
			EventSystem.Instance.Emit(EEventName.OnReceiveActivityData, item2.Key, (IReadOnlyList<int>)item2.Value);
		}
		RefreshShowingActivities();
		RefreshActivityFirstUnlockState();
		Log.Instance.Info((ELogModule)202, (ELogAuthor)38, "ActivityRequest 收到活动数据", default(ReadOnlySpan<(string, object)>));
	}

	public void OnReceiveActivityRead(int activityId)
	{
		if (ActivityMap.TryGetValue(activityId, out ActivityBaseData value))
		{
			value.SetFirstOpenFalse();
		}
	}

	public void OnActivityUpdate(IReadOnlyList<ActivityData> data)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected I4, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected I4, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected I4, but got Unknown
		foreach (ActivityData datum in data)
		{
			if (ActivityManager.GetActivityController(datum.Type) != null)
			{
				try
				{
					ActivityBaseData orCreateActivity = GetOrCreateActivity(datum);
					orCreateActivity?.Phrase(datum);
					TrySetLimitEndTimeCheck(orCreateActivity);
				}
				catch (Exception ex)
				{
					OpenActivityErrorConfirmBox(datum.Id, (int)datum.Type);
					if (ex != null)
					{
						Exception ex2 = ex;
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("id", datum.Id);
						buffer[1] = ("error", ex2.Message);
						instance.ErrorWithStack((ELogModule)202, (ELogAuthor)38, "[Activity]Phrase执行异常", ex2, (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[Activity]Phrase执行异常", new ReadOnlySpan<(string, object)>(("id", (object)datum.Id)));
					}
				}
			}
			else
			{
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)28, "尚未实现活动", new ReadOnlySpan<(string, object)>(("type", (object)datum.Type)));
			}
		}
		ReportFinishSinkLog(data);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (ActivityData datum2 in data)
		{
			if (!dictionary.ContainsKey((int)datum2.Type))
			{
				dictionary[(int)datum2.Type] = new List<int>();
			}
			dictionary[(int)datum2.Type].Add(datum2.Id);
		}
		foreach (KeyValuePair<int, List<int>> item in dictionary)
		{
			EventSystem.Instance.Emit(EEventName.OnReceiveActivityData, item.Key, (IReadOnlyList<int>)item.Value);
		}
		RefreshShowingActivities();
		if (GameModeModel.Instance.WorldDone)
		{
			RefreshActivityFirstUnlockState();
		}
		EventSystem.Instance.Emit(EEventName.OnActivityUpdate);
	}

	public void OnDisableActivity(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			if (ActivityMap.TryGetValue(id, out ActivityBaseData value))
			{
				value.ActivityClose();
				value.ForceClose();
			}
		}
		RefreshShowingActivities();
		EventSystem.Instance.Emit(EEventName.OnActivityUpdate);
	}

	private void ReportFinishSinkLog(IReadOnlyList<ActivityData> data)
	{
		foreach (ActivityData datum in data)
		{
			if (ActivityMap.TryGetValue(datum.Id, out ActivityBaseData value))
			{
				value.TryReportFinishSinkLog();
			}
		}
	}

	private ActivityBaseData? GetOrCreateActivity(ActivityData data)
	{
		if (ActivityMap.TryGetValue(data.Id, out ActivityBaseData value))
		{
			return value;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		long num = MathUtils.Instance.LongToBigInt(data.BeginShowTime);
		long num2 = MathUtils.Instance.LongToBigInt(data.BeginOpenTime);
		if (serverTime <= (double)num && serverTime <= (double)num2)
		{
			long checkTime = Math.Min(num2, num);
			SetActivityTimeCheck(checkTime, data.Id, isOpen: true);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", data.Id);
			buffer[1] = ("ShowTime", num);
			buffer[2] = ("OpenTime", num2);
			instance.Info((ELogModule)202, (ELogAuthor)38, "活动待开启", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		long val = MathUtils.Instance.LongToBigInt(data.EndShowTime);
		long val2 = MathUtils.Instance.LongToBigInt(data.EndOpenTime);
		long checkTime2 = Math.Max(val, val2);
		SetActivityTimeCheck(checkTime2, data.Id, isOpen: false);
		value = ActivityController.Instance.CreateActivityData(data);
		ActivityMap[data.Id] = value;
		CurrentActivityIds.Add(data.Id);
		return value;
	}

	private void TrySetLimitEndTimeCheck(ActivityBaseData? activity)
	{
		if (activity != null && activity.OpenType == 2 && activity.TimeType == EActivityTimeType.TimeLimit)
		{
			SetActivityTimeCheck(activity.EndLimitTime, activity.Id, isOpen: false);
		}
	}

	private void SetActivityTimeCheck(long checkTime, int activityId, bool isOpen)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		if (!ActivityTimeStampSet.Contains(checkTime) && !((double)checkTime < TimeUtil.Instance.GetServerTime()))
		{
			double num = MathUtils.Instance.GetRandomRange(0.0, 10.0) * (double)TimeUtil.Instance.InverseMillisecond;
			double num2 = (double)(checkTime * TimeUtil.Instance.InverseMillisecond) + num + 20.0;
			string text = StringUtils.Format("活动开启关闭时间倒计时 [ActivityId:{0}, IsOpen:{1}]", new string[2]
			{
				activityId.ToString(),
				isOpen.ToString()
			});
			TimerHandle val = TimerSystem.RealTimeInstance.EmitOnTime((TTimerAction)((float _) =>
			{
				ActivityTimeStampCheck(checkTime);
			}), num2, (Stat)null, text, true, 1f);
			if (val != null)
			{
				ActivityTimeStampSet.Add(checkTime);
				ActivityTimeStampHandleMap[checkTime] = val;
			}
		}
	}

	private void ActivityTimeStampCheck(long checkTime)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)202, (ELogAuthor)38, "ActivityTimeStampCheck 活动开始结束时间检查", default(ReadOnlySpan<(string, object)>));
		ActivityController.Instance.RequestActivityData();
		if (ActivityTimeStampHandleMap.TryGetValue(checkTime, out TimerHandle value))
		{
			TimerSystem.RealTimeInstance.Remove(value);
			ActivityTimeStampHandleMap.Remove(checkTime);
		}
		ActivityTimeStampSet.Remove(checkTime);
	}

	public bool GetIfFunctionOpen()
	{
		return FunctionModel.Instance.IsOpen(10053);
	}

	private bool ShouldDefaultToNewbieTab()
	{
		ActivitySevenDaySignData newcomerSignInActivityData = GetNewcomerSignInActivityData();
		if (newcomerSignInActivityData == null)
		{
			return false;
		}
		return !newcomerSignInActivityData.IsAllSignRewardReceived();
	}

	private ActivitySevenDaySignData? GetNewcomerSignInActivityData()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> activitiesByType = GetActivitiesByType(2);
		if (activitiesByType == null || activitiesByType.Count <= 0)
		{
			return null;
		}
		foreach (ActivityBaseData item in activitiesByType)
		{
			if (!(item is ActivitySevenDaySignData activitySevenDaySignData))
			{
				continue;
			}
			Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(activitySevenDaySignData.Id);
			if (activitySignById.HasValue)
			{
				ActivitySign valueOrDefault = activitySignById.GetValueOrDefault();
				if (valueOrDefault.Type == 3 && activitySevenDaySignData.CheckIfInOpenTime())
				{
					return activitySevenDaySignData;
				}
			}
		}
		return null;
	}

	private int? FindTabIdByFilterTabType(IActivityCategoryTabData[] tabDataList, int filterTabType)
	{
		foreach (IActivityCategoryTabData activityCategoryTabData in tabDataList)
		{
			if (!activityCategoryTabData.IsLineType && activityCategoryTabData.Id.HasValue)
			{
				List<ActivityBaseData> activities = activityCategoryTabData.Activities;
				if (activities != null && activities.Exists((ActivityBaseData activity) =>
				{
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					ref Nullable localConfig = ref activity.LocalConfig;
					if (!localConfig.HasValue)
					{
						return false;
					}
					Activity valueOrDefault = localConfig.GetValueOrDefault();
					return valueOrDefault.FilterTabType == filterTabType;
				}))
				{
					return activityCategoryTabData.Id;
				}
			}
		}
		return null;
	}

	public int? GetDefaultOpenTabId(IActivityCategoryTabData[] tabDataList)
	{
		if (tabDataList == null || tabDataList.Length == 0)
		{
			return null;
		}
		int filterTabType = ((!ShouldDefaultToNewbieTab()) ? 1 : 2);
		int? result = FindTabIdByFilterTabType(tabDataList, filterTabType);
		if (result.HasValue)
		{
			return result;
		}
		foreach (IActivityCategoryTabData activityCategoryTabData in tabDataList)
		{
			if (!activityCategoryTabData.IsLineType)
			{
				return activityCategoryTabData.Id;
			}
		}
		return null;
	}

	public bool GetIfShowActivity()
	{
		if (!GetIfFunctionOpen())
		{
			return false;
		}
		return true;
	}

	public Dictionary<int, ActivityBaseData> GetAllActivityMap()
	{
		return ActivityMap;
	}

	public ActivityBaseData? GetActivityById(int id)
	{
		if (!ActivityMap.TryGetValue(id, out ActivityBaseData value))
		{
			return null;
		}
		return value;
	}

	public bool IsActivityOpen(int id)
	{
		if (ActivityMap.TryGetValue(id, out ActivityBaseData value))
		{
			return value.CheckIfInShowTime();
		}
		return false;
	}

	public List<ActivityBaseData> GetActivitiesByType(int type)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		List<ActivityBaseData> list = new List<ActivityBaseData>();
		foreach (ActivityBaseData value in ActivityMap.Values)
		{
			_ = value.Type;
			if ((int)value.Type == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<ActivityBaseData> GetCurrentActivitiesByType(int type)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		List<ActivityBaseData> list = new List<ActivityBaseData>();
		foreach (ActivityBaseData value in CurrentShowingActivitiesMap.Values)
		{
			if ((int)value.Type == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<ActivityBaseData> GetCurrentActivitiesByType(ActivityType type)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> list = new List<ActivityBaseData>();
		foreach (ActivityBaseData value in CurrentShowingActivitiesMap.Values)
		{
			if (value.Type == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<ActivityBaseData> GetCurrentShowingActivities()
	{
		List<ActivityBaseData> list = new List<ActivityBaseData>(CurrentShowingActivitiesMap.Values);
		list.RemoveAll((ActivityBaseData data) => data.IsHiddenByConfig());
		foreach (ActivityBaseData item in list)
		{
			item.UpdateImportantBubble();
		}
		SortActivityList(list);
		return list;
	}

	public bool IsHasShowingRecommendRecActivity()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityBaseData currentShowingActivity in GetCurrentShowingActivities())
		{
			if (currentShowingActivity.LocalConfig.HasValue)
			{
				Activity value = currentShowingActivity.LocalConfig.Value;
				if (value.IsTabEffectNotice)
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<ActivityBaseData> GetDebugFilterActivityDataList()
	{
		List<ActivityBaseData> list = new List<ActivityBaseData>(CurrentShowingActivitiesMap.Values);
		if (DebugFilterMode)
		{
			list.RemoveAll((ActivityBaseData data) => !DebugFilterShowActivityIds.Contains(data.Id));
		}
		list.RemoveAll((ActivityBaseData data) => data.IsHiddenByConfig());
		return list;
	}

	public bool HaveShowingActivity()
	{
		return GetCurrentShowingActivities().Count > 0;
	}

	public bool GetIsActivityShowingByType(int type)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (CurrentShowingActivitiesMap == null || CurrentShowingActivitiesMap.Count == 0)
		{
			return false;
		}
		foreach (ActivityBaseData value in CurrentShowingActivitiesMap.Values)
		{
			if ((int)value.Type == type)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshShowingActivities()
	{
		CurrentRemoveActivities.Clear();
		CurrentAddActivities.Clear();
		CurrentLimitEndActivities.Clear();
		foreach (KeyValuePair<int, ActivityBaseData> item in ActivityMap)
		{
			ActivityBaseData value = item.Value;
			bool flag = value.CheckIfInShowTime();
			if (CurrentShowingActivitiesMap.ContainsKey(value.Id) && !flag)
			{
				value.UnRegisterEvents();
				CurrentRemoveActivities.Add(value.Id);
				CurrentShowingActivitiesMap.Remove(value.Id);
			}
			else if (!CurrentShowingActivitiesMap.ContainsKey(value.Id) & flag)
			{
				CurrentAddActivities.Add(value.Id);
				CurrentShowingActivitiesMap[value.Id] = value;
			}
			RefreshLimitTimeEndState(value, flag);
		}
		if (CurrentRemoveActivities.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnActivityClose, (IReadOnlySet<int>)CurrentRemoveActivities);
			EventSystem.Instance.Emit(EEventName.OnActivityUpdate);
		}
		if (CurrentAddActivities.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnActivityOpen, (IReadOnlySet<int>)CurrentAddActivities);
			EventSystem.Instance.Emit(EEventName.OnActivityUpdate);
		}
		if (CurrentLimitEndActivities.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnActivityLimitTimeEnd, (IReadOnlySet<int>)CurrentLimitEndActivities);
			EventSystem.Instance.Emit(EEventName.OnActivityUpdate);
		}
	}

	private void RefreshLimitTimeEndState(ActivityBaseData activity, bool showState)
	{
		if (!showState || activity.OpenType != 2)
		{
			InLimitTimeActivities.Remove(activity.Id);
		}
		else if (activity.TimeType == EActivityTimeType.TimeLimit)
		{
			InLimitTimeActivities.Add(activity.Id);
		}
		else if (InLimitTimeActivities.Remove(activity.Id))
		{
			CurrentLimitEndActivities.Add(activity.Id);
		}
	}

	private void RefreshActivityFirstUnlockState()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityBaseData currentShowingActivity in GetCurrentShowingActivities())
		{
			int activityCacheData = GetActivityCacheData(currentShowingActivity.Id, 0, -100, 0, 0);
			if (currentShowingActivity.IsUnLock() && activityCacheData == 0)
			{
				IActivityControllerBase activityController = ActivityManager.GetActivityController(currentShowingActivity.Type);
				activityController?.OnActivityFirstUnlock(currentShowingActivity);
				if (currentShowingActivity.TimeType == EActivityTimeType.TimeLimit)
				{
					activityController?.OnShowActivityFirstUnlockView(currentShowingActivity);
				}
				SaveActivityData(currentShowingActivity.Id, -100, 0, 0, 1);
			}
		}
	}

	public void SaveActivityData(int activityId, int key1, int key2, int key3, int value)
	{
		ActivityBaseData activityById = GetActivityById(activityId);
		ActivityCache.SaveCacheData(activityById, key1, key2, key3, value);
	}

	public int GetActivityCacheData(int activityId, int defaultValue, int key1, int key2, int key3)
	{
		ActivityBaseData activityById = GetActivityById(activityId);
		return ActivityCache.GetCacheData(activityById, defaultValue, key1, key2, key3);
	}

	public void SaveActivityDataByKey(int activityId, int key, int value)
	{
		ActivityBaseData activityById = GetActivityById(activityId);
		ActivityCache.SaveCacheDataByKey(activityById, key, value);
	}

	public int GetActivityCacheDataByKey(int activityId, int defaultValue, int key)
	{
		ActivityBaseData activityById = GetActivityById(activityId);
		return ActivityCache.GetCacheDataByKey(activityById, defaultValue, key);
	}

	public static void SortActivityList<T>(List<T> activityDataList) where T : ActivityBaseData
	{
		foreach (T activityData in activityDataList)
		{
			activityData.CacheSortSinkState();
		}
		activityDataList.Sort(SortFunc);
	}

	private static int SortFunc(ActivityBaseData a, ActivityBaseData b)
	{
		if (a.SortSinkStateCached != b.SortSinkStateCached)
		{
			if (!a.SortSinkStateCached)
			{
				return -1;
			}
			return 1;
		}
		if (a.IsShowImportantBubble != b.IsShowImportantBubble)
		{
			if (!a.IsShowImportantBubble)
			{
				return 1;
			}
			return -1;
		}
		if (a.IsShowImportantBubble && b.IsShowImportantBubble)
		{
			long bubbleEndShowTime = a.BubbleEndShowTime;
			long bubbleEndShowTime2 = b.BubbleEndShowTime;
			if (bubbleEndShowTime > 0 && bubbleEndShowTime2 > 0 && bubbleEndShowTime != bubbleEndShowTime2)
			{
				if (bubbleEndShowTime <= bubbleEndShowTime2)
				{
					return -1;
				}
				return 1;
			}
		}
		if (a.Sort != b.Sort)
		{
			return a.Sort - b.Sort;
		}
		if (a.BeginOpenTime != b.BeginOpenTime)
		{
			if (a.BeginOpenTime <= b.BeginOpenTime)
			{
				return -1;
			}
			return 1;
		}
		return a.Id - b.Id;
	}

	public bool GetActivityRedDotState(int activityId)
	{
		return GetActivityById(activityId)?.RedPointShowState ?? false;
	}

	public int GetActivityPermanentFilterId()
	{
		return ActivityPermanentFilterId;
	}

	public void SetActivityPermanentFilterId(int value)
	{
		ActivityPermanentFilterId = value;
	}

	public void SendActivityViewOpenLogData(EActivityViewOpenType openType)
	{
		ActivityViewOpenLogData activityViewOpenLogData = new ActivityViewOpenLogData();
		activityViewOpenLogData.i_open_way = (int)openType;
		LogReportController.Instance.LogReport(activityViewOpenLogData);
	}

	public void SendActivityTabViewOpenLogData(ActivityBaseData openData)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		ActivityTabViewOpenLogData activityTabViewOpenLogData = new ActivityTabViewOpenLogData();
		double serverTime = TimeUtil.Instance.GetServerTime();
		double a = ((openData.EndOpenTime == 0L) ? 0.0 : ((double)(int)openData.EndOpenTime - serverTime));
		activityTabViewOpenLogData.i_activity_id = openData.Id;
		activityTabViewOpenLogData.i_activity_type = (int)openData.Type;
		activityTabViewOpenLogData.i_time_left = (int)Math.Round(a);
		activityTabViewOpenLogData.i_unlock = (openData.IsUnLock() ? 1 : 0);
		if (openData.TimeType == EActivityTimeType.Permanent)
		{
			activityTabViewOpenLogData.i_type = 3;
		}
		else
		{
			Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(openData.Id);
			Activity valueOrDefault;
			if (activityConfig.HasValue)
			{
				valueOrDefault = activityConfig.GetValueOrDefault();
				if (valueOrDefault.FilterTabType == 1)
				{
					activityTabViewOpenLogData.i_type = 1;
					goto IL_00d8;
				}
			}
			if (activityConfig.HasValue)
			{
				valueOrDefault = activityConfig.GetValueOrDefault();
				if (valueOrDefault.FilterTabType == 3)
				{
					activityTabViewOpenLogData.i_type = 2;
				}
			}
		}
		goto IL_00d8;
		IL_00d8:
		if (activityTabViewOpenLogData.i_type == 0)
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)44, "[活动埋点] 活动类型未定义，埋点记录为0. 活动Id: " + openData.Id, default(ReadOnlySpan<(string, object)>));
		}
		LogReportController.Instance.LogReport(activityTabViewOpenLogData);
	}

	public ActivityViewJumpClickLogData GetDefaultActivityViewJumpClickLogData(ActivityBaseData openData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		ActivityViewJumpClickLogData activityViewJumpClickLogData = new ActivityViewJumpClickLogData();
		activityViewJumpClickLogData.i_activity_id = openData.Id;
		activityViewJumpClickLogData.i_activity_type = (int)openData.Type;
		switch (openData.GetActivityOpenStatus())
		{
		case EActivityOpenStatus.Unlocked:
			activityViewJumpClickLogData.i_unlock = 1;
			activityViewJumpClickLogData.i_scene = 3;
			break;
		case EActivityOpenStatus.PreGuideQuestPending:
			activityViewJumpClickLogData.i_unlock = 1;
			activityViewJumpClickLogData.i_scene = 2;
			break;
		case EActivityOpenStatus.CanPreOpen:
			activityViewJumpClickLogData.i_unlock = 3;
			activityViewJumpClickLogData.i_scene = 1;
			break;
		case EActivityOpenStatus.Locked:
			activityViewJumpClickLogData.i_unlock = 2;
			activityViewJumpClickLogData.i_scene = 3;
			break;
		}
		return activityViewJumpClickLogData;
	}

	public void SendActivityViewJumpClickLogData(ActivityBaseData openData)
	{
		ActivityViewJumpClickLogData defaultActivityViewJumpClickLogData = GetDefaultActivityViewJumpClickLogData(openData);
		LogReportController.Instance.LogReport(defaultActivityViewJumpClickLogData);
	}

	public void SendActivityViewJumpClickLogData(ActivityViewJumpClickLogData logData)
	{
		LogReportController.Instance.LogReport(logData);
	}

	public void SendActivityLockConditionLogData(ActivityBaseData openData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		ActivityLockConditionClickLogData activityLockConditionClickLogData = new ActivityLockConditionClickLogData();
		activityLockConditionClickLogData.i_activity_id = openData.Id;
		activityLockConditionClickLogData.i_activity_type = (int)openData.Type;
		LogReportController.Instance.LogReport(activityLockConditionClickLogData);
	}

	public void SendActivityFinishSinkLogData(ActivityBaseData activityData)
	{
		ActivityFinishSinkLogData activityFinishSinkLogData = new ActivityFinishSinkLogData();
		activityFinishSinkLogData.i_activity_id = activityData.Id;
		LogReportController.Instance.LogReport(activityFinishSinkLogData);
	}

	public void SendActivityGotoClickLogData(int activityId, int type, int scene)
	{
		ActivityGotoClickLogData activityGotoClickLogData = new ActivityGotoClickLogData();
		activityGotoClickLogData.i_activity_id = activityId;
		activityGotoClickLogData.i_type = type;
		activityGotoClickLogData.i_scene = scene;
		LogReportController.Instance.LogReport(activityGotoClickLogData);
	}

	private void InitActivityLevelFuncMap()
	{
		IActivityLevelFunc value = new IActivityLevelFunc
		{
			CheckIsActivityLevel = ActivityMowingController.Instance.CheckIsActivityLevel,
			GetLevelRecommendLevel = ActivityMowingController.Instance.GetRecommendLevel
		};
		ActivityLevelFuncMap[9] = value;
	}

	public bool GetActivityLevelUnlockState(int type, int levelId)
	{
		return ActivityManager.GetActivityController(type)?.GetActivityLevelUnlockState(levelId) ?? true;
	}

	public int GetActivityLevelRecommendLevel(int instanceId, int worldLevel, int activityType)
	{
		if (ActivityLevelFuncMap.TryGetValue(activityType, out IActivityLevelFunc value))
		{
			return value.GetLevelRecommendLevel(instanceId, worldLevel);
		}
		return 0;
	}

	public (bool, int) CheckActivityLevelBelongToType(int instanceId)
	{
		foreach (KeyValuePair<int, IActivityLevelFunc> item in ActivityLevelFuncMap)
		{
			int key = item.Key;
			bool flag = item.Value.CheckIsActivityLevel(instanceId);
			if (flag)
			{
				return (flag, key);
			}
		}
		return (false, 0);
	}

	public bool GetActivityMapMarkState(int type, int markId)
	{
		return ActivityManager.GetActivityController(type)?.GetActivityMapMarkState(markId) ?? false;
	}

	public (bool, string, long) GetTimeVisibleAndRemainTime(ActivityBaseData activityData, string? formationTimeText = null)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		bool flag = activityData.CheckIfInShowTime();
		bool flag2 = activityData.CheckIfInOpenTime();
		if (!flag2 && !flag)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("ActiveClose"), (string)null);
			return (false, localTextNew, -1L);
		}
		long endOpenTime = activityData.EndOpenTime;
		long endShowTime = activityData.EndShowTime;
		long endLimitTime = activityData.EndLimitTime;
		string text = "";
		bool flag3 = true;
		long num = 0L;
		Nullable localConfig = activityData.LocalConfig;
		int num2;
		Activity val;
		if (!localConfig.HasValue)
		{
			num2 = 0;
		}
		else
		{
			val = localConfig.Value;
			num2 = val.TimeIsDisplay;
		}
		int num3 = num2;
		if (localConfig.HasValue)
		{
			val = localConfig.GetValueOrDefault();
			if (val.OpenType == 2)
			{
				bool flag4 = activityData.CheckIfInLimitTime();
				flag3 = flag & flag4;
				if (flag3)
				{
					switch (num3)
					{
					case 1:
						num = 0L;
						text = ActivityForeverTimeText;
						break;
					case 0:
						num = endLimitTime;
						text = ActivityRemainingTimeReward;
						break;
					}
				}
				goto IL_0185;
			}
		}
		if (localConfig.HasValue)
		{
			val = localConfig.GetValueOrDefault();
			if (val.OpenType == 1)
			{
				flag3 = num3 == 1;
				text = ActivityForeverTimeText;
				goto IL_0185;
			}
		}
		if (localConfig.HasValue)
		{
			val = localConfig.GetValueOrDefault();
			if (val.OpenType == 0)
			{
				if (endOpenTime != 0L && endShowTime != 0L)
				{
					flag3 = true;
					num = (flag2 ? endOpenTime : endShowTime);
					text = (flag2 ? ActivityRemainTimeText : ActivityCdTimeText);
				}
				if (endOpenTime == 0L && endShowTime != 0L)
				{
					flag3 = true;
					num = endShowTime;
					text = ActivityCdTimeText;
				}
				if (endOpenTime == 0L && endShowTime == 0L)
				{
					flag3 = num3 == 1;
					text = ActivityForeverTimeText;
				}
			}
		}
		goto IL_0185;
		IL_0185:
		if (flag3 && num > 0)
		{
			text = GetRemainTimeText(num, formationTimeText ?? text) ?? "";
		}
		return (flag3, text, num);
	}

	public string GetRemainTimeText(long endTime, string text)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)endTime - serverTime, 1.0);
		(ETimeType, ETimeType) timeTypeData = GetTimeTypeData((long)num);
		string text2 = TimeUtil.Instance.GetCountDownDataFormat2(num, timeTypeData.Item1, timeTypeData.Item2).CountDownText ?? "";
		return StringUtils.Format(text, new string[1] { text2 });
	}

	private (ETimeType, ETimeType) GetTimeTypeData(long remainTime)
	{
		if (remainTime > 86400)
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > 3600)
		{
			return ((ETimeType)2, (ETimeType)1);
		}
		if (remainTime > 60)
		{
			return ((ETimeType)1, (ETimeType)0);
		}
		return ((ETimeType)0, (ETimeType)0);
	}

	public List<IActivityConditionData> GetActivityConditionData(ActivityBaseData activityData)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int conditionGroupId = ((!activityData.HasPreOpenCondition()) ? activityData.ConditionGroupId : activityData.PreOpenConditionGroupId);
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionGroupId);
		int[] array = groupConditionIds;
		foreach (int num in array)
		{
			bool flag = false;
			int[] array2 = groupConditionIds;
			Condition val;
			foreach (int num2 in array2)
			{
				if (num2 == num)
				{
					continue;
				}
				Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(num2);
				object obj;
				if (!conditionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					val = conditionConfig.GetValueOrDefault();
					obj = val.GetContainingCheckArray();
				}
				int[] array3 = (int[])obj;
				if (array3 == null)
				{
					continue;
				}
				int[] array4 = array3;
				for (int k = 0; k < array4.Length; k++)
				{
					if (array4[k] == num)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			Nullable conditionConfig2 = ConditionConfig.Instance.GetConditionConfig(num);
			if (!conditionConfig2.HasValue)
			{
				continue;
			}
			ActivityConditionData activityConditionData = BuildConditionData(num, conditionConfig2.Value, activityData.IsActivityConditionFinished(num), isChild: false);
			val = conditionConfig2.Value;
			array2 = val.GetContainingCheckArray();
			foreach (int conditionId in array2)
			{
				Nullable conditionConfig3 = ConditionConfig.Instance.GetConditionConfig(conditionId);
				if (conditionConfig3.HasValue)
				{
					bool flag2 = false;
					LevelConditionCenter instance = LevelConditionCenter.Instance;
					val = conditionConfig3.Value;
					if (instance.GetCondition(val.Type) != null)
					{
						flag2 = LevelGeneralController.Instance.HandleCondition(conditionConfig3.Value, null, conditionGroupId.ToString());
					}
					else
					{
						val = conditionConfig3.Value;
						flag2 = activityData.IsActivityConditionFinished(val.Id);
					}
					ActivityConditionData activityConditionData2 = activityConditionData;
					if (activityConditionData2.ChildDataList == null)
					{
						List<IActivityConditionData> list2 = (activityConditionData2.ChildDataList = new List<IActivityConditionData>());
					}
					activityConditionData.ChildDataList.Add(BuildConditionData(conditionId, conditionConfig3.Value, flag2, isChild: true));
				}
			}
			list.Add(activityConditionData);
		}
		list.Sort(SortConditionData);
		return list;
	}

	private ActivityConditionData BuildConditionData(int conditionId, Condition conditionConfig, bool isFinished, bool isChild)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int accessType = -1;
		if (conditionConfig.AccessId != 0)
		{
			AccessPath value = GetWayConfig.Instance.GetConfigById(conditionConfig.AccessId).Value;
			accessType = value.SkipName;
		}
		return new ActivityConditionData
		{
			ConditionId = conditionId,
			ConditionTextId = conditionConfig.Description,
			IsFinished = isFinished,
			AccessId = conditionConfig.AccessId,
			AccessType = accessType,
			IsChild = isChild
		};
	}

	private int SortConditionData(IActivityConditionData a, IActivityConditionData b)
	{
		int isFinished = (a.IsFinished ? 1 : 0);
		int isFinished2 = (b.IsFinished ? 1 : 0);
		if (isFinished != isFinished2)
		{
			return isFinished - isFinished2;
		}
		int[] array = new int[2] { a.AccessType, b.AccessType };
		int[] array2 = new int[2];
		for (int i = 0; i < array.Length; i++)
		{
			int num = 2;
			switch (array[i])
			{
			case 7:
				num = 0;
				break;
			case 16:
				num = 1;
				break;
			}
			array2[i] = num;
		}
		return array2[0] - array2[1];
	}

	public bool CheckBubbleHasClicked(int activityId, EActivityBubbleType bubbleType)
	{
		return GetActivityCacheData(activityId, 0, 1011, (int)bubbleType, 0) == 1;
	}

	public void SetBubbleHasClicked(int activityId, EActivityBubbleType bubbleType)
	{
		SaveActivityData(activityId, 1011, (int)bubbleType, 0, 1);
	}

	private bool IsInTimeInterval(int[]? interval, int numberDay)
	{
		if (interval != null && interval.Length >= 1 && numberDay >= interval[0])
		{
			return numberDay < interval[1];
		}
		return false;
	}

	public EActivityBubbleType GetBubbleTypeByTimeInterval(ActivityTimeShow timeShowConfig, int numberDay)
	{
		if (IsInTimeInterval(timeShowConfig.WhiteInterval(), numberDay))
		{
			return EActivityBubbleType.Normal;
		}
		if (IsInTimeInterval(timeShowConfig.YellowInterval(), numberDay))
		{
			return EActivityBubbleType.Remind;
		}
		if (IsInTimeInterval(timeShowConfig.RedInterval(), numberDay))
		{
			return EActivityBubbleType.Important;
		}
		return EActivityBubbleType.None;
	}

	public void SetForceHideActivityTimeTextFlag(bool bVisible)
	{
		ForceHideActivityTimeTextFlag = bVisible;
	}

	public bool GetForceHideActivityTimeTextFlag()
	{
		return false;
	}

	public void SetDebugFilterMode(bool bFilterOn, List<int>? filterActivityIdList = null)
	{
		DebugFilterMode = bFilterOn;
		if (filterActivityIdList != null)
		{
			DebugFilterShowActivityIds = filterActivityIdList;
		}
		foreach (ActivityBaseData value in CurrentShowingActivitiesMap.Values)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, value.Id);
		}
	}

	public void OpenActivityErrorConfirmBox(int activityId, int type)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
		string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("ActivityErrorTips", (string)null) ?? "", new string[2]
		{
			activityId.ToString(),
			type.ToString()
		});
		confirmBoxDataNew.SetTextArgs(text);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void SetDebugPermanentFilterVisible(bool bFilterOn)
	{
		DebugPermanentFilterVisible = bFilterOn;
	}

	public bool GetDebugPermanentFilterVisible()
	{
		return DebugPermanentFilterVisible;
	}

	public static ActivityModel GetOrCreateInstance()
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
		_Instance = new ActivityModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
