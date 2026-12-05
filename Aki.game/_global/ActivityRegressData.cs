using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

public class ActivityRegressData : ActivityBaseData
{
	private RegressData? RegressRawData;

	private const int ACTIVITY_REGRESS_REWARD_BTN_CLICK_KEY = 100;

	private readonly Dictionary<int, ActivityTask> ActivityInternalTaskMap = new Dictionary<int, ActivityTask>();

	private readonly Dictionary<int, int> ActivityScoreRewardTotalNeedScoreMap = new Dictionary<int, int>();

	private long ActivityRecallDailyTaskRefreshTime;

	public int CurrentUseTrialRole;

	public bool DisposableReward;

	private int PrevBpExpInternal;

	private List<RegressBonusReward>? SortedRegressBonusRewardConfigList;

	private readonly List<ERegressQuestionnaireType> CheckQuestionnaireTypes = new List<ERegressQuestionnaireType>
	{
		ERegressQuestionnaireType.Type1,
		ERegressQuestionnaireType.Type2
	};

	private readonly Dictionary<ERegressTaskType, List<RegressQuest>> RegressTaskMapping = new Dictionary<ERegressTaskType, List<RegressQuest>>();

	public int PrevBpExp => PrevBpExpInternal;

	public ERegressGrade Grade
	{
		get
		{
			if (RegressRawData != null)
			{
				return (ERegressGrade)RegressRawData.GradeId;
			}
			return ERegressGrade.None;
		}
		set
		{
			if (RegressRawData != null)
			{
				RegressRawData.GradeId = (int)value;
			}
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		RegressRawData = data.RegressData;
		if (RegressRawData == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)64, "回流活动-ActivityRegressData.PhraseEx()->", new ReadOnlySpan<(string, object)>(("协议下发的活动数据没有回流活动相关的, data:", (object)RegressRawData)));
			return;
		}
		if (RegressRawData.SignRewards == null)
		{
			Log.Instance.Warn((ELogModule)242, (ELogAuthor)64, "回流活动-ActivityRegressData.PhraseEx()->", new ReadOnlySpan<(string, object)>(("协议下发的回流活动数据没有签到数据, data:", (object)RegressRawData.SignRewards)));
		}
		if (RegressRawData.ActivityTasks == null)
		{
			Log.Instance.Warn((ELogModule)242, (ELogAuthor)64, "回流活动-ActivityRegressData.PhraseEx()->", new ReadOnlySpan<(string, object)>(("协议下发的回流活动数据没有任务数据, data:", (object)RegressRawData.ActivityTasks)));
		}
		if (RegressRawData.ScoreRewards == null)
		{
			Log.Instance.Warn((ELogModule)242, (ELogAuthor)64, "回流活动-ActivityRegressData.PhraseEx()->", new ReadOnlySpan<(string, object)>(("协议下发的回流活动数据没有已经领取的积分奖励, data:", (object)RegressRawData.ScoreRewards)));
		}
		DisposableReward = RegressRawData.DisposableReward;
		CurrentUseTrialRole = RegressRawData.CurUseTrialRoleId;
		ParseTrialRoles(RegressRawData.RoleInfo);
		TrialRoleModel.Instance.SetCurUseTrialRole(CurrentUseTrialRole, RegressRawData.CurUseRoleInfo);
		EndOpenTimeInternal = RegressRawData.EndTime;
		EndShowTimeInternal = EndOpenTimeInternal;
		if (EndOpenTimeInternal == 0L)
		{
			ForceClose();
		}
		ActivityRecallDailyTaskRefreshTime = RegressRawData.NextRefreshTime;
		ActivityInternalTaskMap.Clear();
		foreach (ActivityTask activityTask in RegressRawData.ActivityTasks)
		{
			ActivityInternalTaskMap[activityTask.Id] = activityTask;
		}
		RefreshScoreRewardNeedScoreList();
		RefreshRegressTaskMapping();
		RefreshPrevBpExp();
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityRegressModel.Instance.ActivityId);
	}

	private void ParseTrialRoles(RepeatedField<NewTrialRoleInfo> roleList)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		List<ITrialRoleCreateData> list = new List<ITrialRoleCreateData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (NewTrialRoleInfo role in roleList)
		{
			list.Add(new TrialRoleCreateData
			{
				TrialRoleId = role.TrialRoleId,
				IsUnlocked = true
			});
			int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(role.TrialRoleId);
			if (num.HasValue)
			{
				hashSet.Add(num.Value);
			}
		}
		Dictionary<int, List<TrialRoleInfo>> dictionary = TrialRoleConfig.Instance?.GetTrialRoleAllConfigByType(ETrialRoleType.ReturnSupportTrial);
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, List<TrialRoleInfo>> item in dictionary)
			{
				int key = item.Key;
				List<TrialRoleInfo> value = item.Value;
				if (!hashSet.Contains(key) && value.Count > 0)
				{
					TrialRoleCreateData trialRoleCreateData = new TrialRoleCreateData();
					TrialRoleInfo val = value[0];
					trialRoleCreateData.TrialRoleId = val.Id;
					trialRoleCreateData.IsUnlocked = false;
					list.Add(trialRoleCreateData);
				}
			}
		}
		TrialRoleModel.Instance.AddTrialRoles(list);
	}

	public EActivityRecallState GetActivityState()
	{
		if (!IsUnLock())
		{
			return EActivityRecallState.UnOpen;
		}
		if (RegressRawData == null || RegressRawData.EndTime == 0L)
		{
			return EActivityRecallState.UnOpen;
		}
		if (CheckIfInOpenTime())
		{
			return EActivityRecallState.Opening;
		}
		return EActivityRecallState.UnOpen;
	}

	public override bool CheckIfInOpenTime()
	{
		return CheckIfInTimeInterval(BeginOpenTime, EndOpenTime);
	}

	public double GetActivityOpenTimeLeft()
	{
		long endOpenTime = EndOpenTime;
		return Math.Max(0.0, (double)endOpenTime - TimeUtil.Instance.GetServerTime());
	}

	public bool IsActivityOpen()
	{
		return GetActivityState() == EActivityRecallState.Opening;
	}

	public ERegressRewardState GetSignRewardState(int day)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		ActivityTask signRewardRawData = GetSignRewardRawData(day);
		if (signRewardRawData == null)
		{
			return ERegressRewardState.UnReach;
		}
		ActivityTaskState status = signRewardRawData.Status;
		return (int)status switch
		{
			0 => ERegressRewardState.UnReach, 
			1 => ERegressRewardState.Reached, 
			2 => ERegressRewardState.Claim, 
			_ => ERegressRewardState.UnReach, 
		};
	}

	public bool HasSignRewardCanClaimed()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (RegressRawData == null)
		{
			return false;
		}
		foreach (ActivityTask signReward in RegressRawData.SignRewards)
		{
			if ((int)signReward.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	private ActivityTask? GetSignRewardRawData(int day)
	{
		if (RegressRawData == null)
		{
			return null;
		}
		RepeatedField<ActivityTask> signRewards = RegressRawData.SignRewards;
		if (day - 1 < 0 || day - 1 >= signRewards.Count)
		{
			return null;
		}
		return signRewards[day - 1];
	}

	public bool CheckHaveTaskRewardCanGet()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if (GetRegressTaskProgressFloat01() >= 1.0)
		{
			return false;
		}
		if (RegressRawData == null)
		{
			return false;
		}
		foreach (ActivityTask activityTask in RegressRawData.ActivityTasks)
		{
			if ((int)activityTask.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public int GetSignRewardEntityId(int day)
	{
		ActivityTask signRewardRawData = GetSignRewardRawData(day);
		if (signRewardRawData == null)
		{
			return 0;
		}
		return signRewardRawData.Id;
	}

	private ActivityTask? GetRawTaskData(int taskId)
	{
		if (!ActivityInternalTaskMap.TryGetValue(taskId, out ActivityTask value))
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)64, "[回流活动]ActivityRegressData.GetRawTaskData->", new ReadOnlySpan<(string, object)>(("获取回流任务数据失败, 服务器没下发该任务数据 taskId:", (object)taskId)));
			return null;
		}
		return value;
	}

	public bool IsRegressTaskScoreOverExp()
	{
		return GetRegressTaskProgressFloat01() >= 1.0;
	}

	public (int, int) GetTaskProgressTuple(int taskId)
	{
		ActivityTask rawTaskData = GetRawTaskData(taskId);
		if (rawTaskData == null)
		{
			return (0, 0);
		}
		int current = rawTaskData.Current;
		int target = rawTaskData.Target;
		return (current, target);
	}

	public ERegressRewardState GetTaskRewardState(int taskId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		ActivityTask rawTaskData = GetRawTaskData(taskId);
		if (rawTaskData == null)
		{
			return ERegressRewardState.UnReach;
		}
		ActivityTaskState status = rawTaskData.Status;
		return (int)status switch
		{
			0 => ERegressRewardState.UnReach, 
			1 => ERegressRewardState.Reached, 
			2 => ERegressRewardState.Claim, 
			_ => ERegressRewardState.UnReach, 
		};
	}

	public string GetNextRefreshTime()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		long activityRecallDailyTaskRefreshTime = ActivityRecallDailyTaskRefreshTime;
		if (activityRecallDailyTaskRefreshTime == 0L)
		{
			return "";
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)activityRecallDailyTaskRefreshTime - serverTime, TimeUtil.Instance.TimeDeviation);
		ETimeType value = (ETimeType)((!(num >= 3600.0)) ? 1 : 2);
		ETimeType value2 = (ETimeType)(num >= 3600.0);
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2).CountDownText ?? "";
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		if (!HasSignRewardCanClaimed() && !CheckRegressScoreRewardReached() && !CheckShowQuestionnaireRedDot() && !CheckShopRedDot() && !CheckTrialRoleRedDot() && !CheckDisposableRewardRedDot() && !HasReachableConstantTask())
		{
			return CheckRegressRewardBtnReached();
		}
		return true;
	}

	public int GetBossDoubleDropCount()
	{
		RegressData? regressRawData = RegressRawData;
		if (regressRawData == null)
		{
			return 0;
		}
		return regressRawData.BossDoubleCount;
	}

	public int GetWeekDoubleDropCount()
	{
		RegressData? regressRawData = RegressRawData;
		if (regressRawData == null)
		{
			return 0;
		}
		return regressRawData.WeekDoubleCount;
	}

	public ERegressRewardState GetQuestionnaireRewardState(int id)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected I4, but got Unknown
		if (RegressRawData == null)
		{
			return ERegressRewardState.UnReach;
		}
		RepeatedField<QuestionTask> question = RegressRawData.Question;
		QuestionTask val = null;
		foreach (QuestionTask item in question)
		{
			if (item.Id == id)
			{
				val = item;
				break;
			}
		}
		if (val == null)
		{
			return ERegressRewardState.UnReach;
		}
		ActivityTaskState status = val.Status;
		return (int)status switch
		{
			0 => ERegressRewardState.UnReach, 
			1 => ERegressRewardState.Reached, 
			2 => ERegressRewardState.Claim, 
			_ => ERegressRewardState.UnReach, 
		};
	}

	public bool CheckShowQuestionnaireRedDot()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActivityOpen())
		{
			return false;
		}
		foreach (ERegressQuestionnaireType checkQuestionnaireType in CheckQuestionnaireTypes)
		{
			Nullable regressQuestionnaireConfig = ActivityRegressConfig.Instance.GetRegressQuestionnaireConfig(checkQuestionnaireType);
			if (regressQuestionnaireConfig.HasValue && IsQuestionnaireUnlock(checkQuestionnaireType))
			{
				RegressInvestigation value = regressQuestionnaireConfig.Value;
				if (GetQuestionnaireRewardState(value.Id) == ERegressRewardState.Reached)
				{
					return true;
				}
			}
		}
		if (!CheckQuestionnaireFirstRedDot())
		{
			return CheckSecondQuestionnaireFirstRedDot();
		}
		return true;
	}

	public bool CheckQuestionnaireFirstRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressQuestionnaireRedDotCheckedInPeriod, (EClientStorageSystemIdType)64);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)64) as ServerStorageBoolean).Get() != true;
	}

	public bool CheckSecondQuestionnaireFirstRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		bool flag = IsQuestionnaireUnlock(ERegressQuestionnaireType.Type2);
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressSecondQuestionnaireRedDotCheckedInPeriod, (EClientStorageSystemIdType)65);
		return ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)65) as ServerStorageBoolean).Get() != true) & flag;
	}

	public bool CheckDisposableRewardRedDot()
	{
		return !DisposableReward;
	}

	public void ResetQuestionnaireRedDot()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)64) as ServerStorageBoolean).Set(false);
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)65) as ServerStorageBoolean).Set(false);
	}

	public void SetQuestionnaireRedDotChecked()
	{
		if (CheckQuestionnaireFirstRedDot())
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)64) as ServerStorageBoolean).Set(true);
		}
		if (CheckSecondQuestionnaireFirstRedDot())
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)65) as ServerStorageBoolean).Set(true);
		}
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool CheckShopRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressShopRedDotCheckedInPeriod, (EClientStorageSystemIdType)63);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)63) as ServerStorageBoolean).Get() != true;
	}

	public bool CheckTrialRoleRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		if (!CheckNewUnLockRole())
		{
			return IsTrialRoleUpgradeRedPoint();
		}
		return true;
	}

	public bool CheckNewUnLockRole()
	{
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressTrialRoleRedDotCheckedInPeriod, (EClientStorageSystemIdType)69);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)69) as ServerStorageBoolean).Get() != true;
	}

	public bool IsTrialRoleUpgradeRedPoint()
	{
		foreach (TrialRoleGroupData trialRole in GetTrialRoleList())
		{
			if (trialRole.CanUpgrade())
			{
				return true;
			}
		}
		return false;
	}

	public List<TrialRoleGroupData> GetTrialRoleList()
	{
		return TrialRoleModel.Instance.GetDataListByType(ETrialRoleType.ReturnSupportTrial);
	}

	public bool CheckDoubleDropRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressDoubleDropRedDotCheckedInPeriod, (EClientStorageSystemIdType)70);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)70) as ServerStorageBoolean).Get() != true;
	}

	public bool CheckRecommendRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressRecommendRedDotCheckedInPeriod, (EClientStorageSystemIdType)71);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)71) as ServerStorageBoolean).Get() != true;
	}

	public bool CheckAdventureRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressAdventureRedDotCheckedInPeriod, (EClientStorageSystemIdType)72);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)72) as ServerStorageBoolean).Get() != true;
	}

	public void ResetShopRemindRedDot()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)63) as ServerStorageBoolean).Set(false);
	}

	public void SetShopRedDotChecked()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)63) as ServerStorageBoolean).Set(true);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void SetTrialRoleRedDotChecked(bool value)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)69) as ServerStorageBoolean).Set(value);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void SetDoubleDropRedDotChecked()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)70) as ServerStorageBoolean).Set(true);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
	}

	public void SetRecommendRedDotChecked()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)71) as ServerStorageBoolean).Set(true);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
	}

	public void SetAdventureRedDotChecked()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)72) as ServerStorageBoolean).Set(true);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
	}

	public (int, int) GetShopIdAndTabIndex()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(859201);
		object obj;
		AccessPath valueOrDefault;
		if (!accessPathConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = accessPathConfig.GetValueOrDefault();
			obj = valueOrDefault.Val1;
		}
		string text = (string)obj;
		object obj2;
		if (!accessPathConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = accessPathConfig.GetValueOrDefault();
			obj2 = valueOrDefault.Val2;
		}
		string text2 = (string)obj2;
		int item = ((!string.IsNullOrEmpty(text)) ? int.Parse(text) : 0);
		int item2 = ((!string.IsNullOrEmpty(text2)) ? int.Parse(text2) : 0);
		return (item, item2);
	}

	public bool IsQuestionnaireUnlock(ERegressQuestionnaireType type)
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		if (type == ERegressQuestionnaireType.Type1)
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("RegressSecondAskSignDay");
		if (!intConfig.HasValue)
		{
			return false;
		}
		return GetSignRewardState(intConfig.Value) == ERegressRewardState.Claim;
	}

	public void SetQuestionnaireReached(int id)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (RegressRawData == null)
		{
			return;
		}
		RepeatedField<QuestionTask> question = RegressRawData.Question;
		QuestionTask val = null;
		foreach (QuestionTask item in question)
		{
			if (item.Id == id)
			{
				val = item;
				break;
			}
		}
		if (val != null && (int)val.Status == 0)
		{
			val.Status = (ActivityTaskState)1;
		}
	}

	public void RefreshRegressTaskMapping()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		RegressTaskMapping.Clear();
		if (RegressRawData == null)
		{
			return;
		}
		foreach (ActivityTask activityTask in RegressRawData.ActivityTasks)
		{
			int id = activityTask.Id;
			Nullable regressQuestConfig = ActivityRegressConfig.Instance.GetRegressQuestConfig(id);
			if (regressQuestConfig.HasValue)
			{
				Dictionary<ERegressTaskType, List<RegressQuest>> regressTaskMapping = RegressTaskMapping;
				RegressQuest value = regressQuestConfig.Value;
				if (!regressTaskMapping.TryGetValue((ERegressTaskType)value.TaskType, out List<RegressQuest> value2))
				{
					value2 = new List<RegressQuest>();
					Dictionary<ERegressTaskType, List<RegressQuest>> regressTaskMapping2 = RegressTaskMapping;
					value = regressQuestConfig.Value;
					regressTaskMapping2[(ERegressTaskType)value.TaskType] = value2;
				}
				value2.Add(regressQuestConfig.Value);
			}
		}
	}

	public List<RegressQuest>? GetRegressTaskListByType(ERegressTaskType taskType)
	{
		if (RegressTaskMapping.TryGetValue(taskType, out List<RegressQuest> value))
		{
			return value;
		}
		return null;
	}

	public List<RegressQuest> GetAllRegressTaskList()
	{
		List<RegressQuest> list = new List<RegressQuest>();
		foreach (KeyValuePair<ERegressTaskType, List<RegressQuest>> item in RegressTaskMapping)
		{
			list.AddRange(item.Value);
		}
		return list;
	}

	public bool HasReachableTask(ERegressTaskType regressTaskType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		List<RegressQuest> regressTaskListByType = GetRegressTaskListByType(regressTaskType);
		if (regressTaskListByType == null)
		{
			return false;
		}
		foreach (RegressQuest item in regressTaskListByType)
		{
			RegressQuest current = item;
			if (GetTaskRewardState(current.Id) == ERegressRewardState.Reached)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasReachableConstantTask()
	{
		if (GetRegressTaskProgressFloat01() >= 1.0)
		{
			return false;
		}
		if (!HasReachableTask(ERegressTaskType.Constant) && !HasReachableTask(ERegressTaskType.Daily))
		{
			return HasReachableTask(ERegressTaskType.Once);
		}
		return true;
	}

	public bool HasReachableCultivateTask()
	{
		return HasReachableTask(ERegressTaskType.Cultivate);
	}

	public double GetRegressTaskProgressFloat01()
	{
		var (num, num2) = GetRegressTaskProgressTuple();
		if (num2 == 0)
		{
			return 0.0;
		}
		return Math.Truncate(Math.Min(1.0, (double)num / (double)num2) * 100.0) / 100.0;
	}

	public int GetRegressTaskScore()
	{
		return GetRegressTaskProgressTuple().Item1;
	}

	private bool IsGetScoreReward(int id)
	{
		if (RegressRawData == null)
		{
			return false;
		}
		foreach (int scoreReward in RegressRawData.ScoreRewards)
		{
			if (scoreReward == id)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsGetPayScoreReward(int id)
	{
		if (RegressRawData == null)
		{
			return false;
		}
		foreach (int payScoreReward in RegressRawData.PayScoreRewards)
		{
			if (payScoreReward == id)
			{
				return true;
			}
		}
		return false;
	}

	public ERegressRewardState GetRegressTaskScoreRewardState(RegressBonusReward config)
	{
		if (IsGetScoreReward(config.Id))
		{
			return ERegressRewardState.Claim;
		}
		if (GetRegressTaskScore() >= config.NeedScore)
		{
			return ERegressRewardState.Reached;
		}
		return ERegressRewardState.UnReach;
	}

	public ERegressRewardState GetRegressTaskPayScoreRewardState(RegressBonusReward config)
	{
		if (IsGetPayScoreReward(config.Id))
		{
			return ERegressRewardState.Claim;
		}
		if (RegressRawData == null || !RegressRawData.PayRewardUnlock)
		{
			return ERegressRewardState.UnReach;
		}
		if (GetRegressTaskScore() >= config.NeedScore)
		{
			return ERegressRewardState.Reached;
		}
		return ERegressRewardState.UnReach;
	}

	public bool CheckRegressScoreRewardReached()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (RegressBonusReward item in ActivityRegressConfig.Instance.GetRegressBonusRewardConfigList(Grade) ?? new List<RegressBonusReward>())
		{
			ERegressRewardState regressTaskScoreRewardState = GetRegressTaskScoreRewardState(item);
			ERegressRewardState regressTaskPayScoreRewardState = GetRegressTaskPayScoreRewardState(item);
			if (regressTaskScoreRewardState == ERegressRewardState.Reached || regressTaskPayScoreRewardState == ERegressRewardState.Reached)
			{
				return true;
			}
		}
		return false;
	}

	public void SetRegressScoreRewardReached(List<int> ids)
	{
		if (RegressRawData == null)
		{
			return;
		}
		foreach (int id in ids)
		{
			RegressRawData.ScoreRewards.Add(id);
		}
		if (!RegressRawData.PayRewardUnlock)
		{
			return;
		}
		foreach (int id2 in ids)
		{
			RegressRawData.PayScoreRewards.Add(id2);
		}
	}

	public bool CheckRegressRewardBtnReached()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 0;
	}

	public void SetRegressRewardBtnReached()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public (int, int) GetRegressTaskProgressTuple()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(20);
		IReadOnlyList<RegressBonusReward>? obj = ActivityRegressConfig.Instance.GetRegressBonusRewardConfigList(Grade) ?? new List<RegressBonusReward>();
		int num = 0;
		foreach (RegressBonusReward item in obj)
		{
			RegressBonusReward current = item;
			num = Math.Max(current.NeedScore, num);
		}
		return (commonItemCount, num);
	}

	private void RefreshScoreRewardNeedScoreList()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ActivityScoreRewardTotalNeedScoreMap.Clear();
		foreach (RegressBonusReward item in ActivityRegressConfig.Instance.GetRegressBonusRewardConfigList(Grade) ?? new List<RegressBonusReward>())
		{
			RegressBonusReward current = item;
			ActivityScoreRewardTotalNeedScoreMap[current.Id] = current.NeedScore;
		}
	}

	public int GetTaskSortPriority(int taskId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		ActivityTask rawTaskData = GetRawTaskData(taskId);
		if (rawTaskData == null)
		{
			return 1;
		}
		ActivityTaskState status = rawTaskData.Status;
		return (int)status switch
		{
			0 => 1, 
			1 => 0, 
			2 => 2, 
			_ => 1, 
		};
	}

	public (int, int) GetRegressTaskRelativeScore(RegressBonusReward config)
	{
		int regressTaskScore = GetRegressTaskScore();
		int key = config.Id - 1;
		int num = 0;
		if (ActivityScoreRewardTotalNeedScoreMap.TryGetValue(key, out var value))
		{
			num = value;
		}
		if (!ActivityScoreRewardTotalNeedScoreMap.TryGetValue(config.Id, out var value2))
		{
			value2 = 0;
		}
		int num2 = value2 - num;
		int item = 0;
		if (regressTaskScore > num)
		{
			item = ((regressTaskScore >= value2) ? num2 : (regressTaskScore - num));
		}
		return (item, num2);
	}

	public bool IsDoubleDropUnlock(EActivityRegressDoubleDropEntryType type)
	{
		switch (type)
		{
		case EActivityRegressDoubleDropEntryType.WorldBoss:
		{
			RegressData? regressRawData2 = RegressRawData;
			if (regressRawData2 == null)
			{
				return false;
			}
			return regressRawData2.BossDoubleUnLock;
		}
		case EActivityRegressDoubleDropEntryType.WeeklyDungeon:
		{
			RegressData? regressRawData = RegressRawData;
			if (regressRawData == null)
			{
				return false;
			}
			return regressRawData.WeekDoubleUnLock;
		}
		default:
			return false;
		}
	}

	public void ResetDoubleDropFirstRedDot()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)67) as ServerStorageBoolean).Set(false);
	}

	public void MarkDoubleDropFirstRedDotShown()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)67) as ServerStorageBoolean).Set(true);
		EventSystem.Instance.Emit(EEventName.RecallActivityInfoUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool CheckDoubleDropFirstRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressDoubleDropFirstRedDotCheckedInPeriod, (EClientStorageSystemIdType)67);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)67) as ServerStorageBoolean).Get() != true;
	}

	public int GetLevelByScore(int score)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBonusReward> sortedRegressBonusRewardConfigList = GetSortedRegressBonusRewardConfigList();
		int i = 0;
		for (int count = sortedRegressBonusRewardConfigList.Count; i < count; i++)
		{
			RegressBonusReward val = sortedRegressBonusRewardConfigList[i];
			if (score < val.NeedScore)
			{
				break;
			}
		}
		return i;
	}

	public IRegressLevelProgressData? GetLevelProgressDataByScore(int score)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBonusReward> sortedRegressBonusRewardConfigList = GetSortedRegressBonusRewardConfigList();
		int i = 0;
		int count = sortedRegressBonusRewardConfigList.Count;
		if (count == 0)
		{
			return null;
		}
		for (; i < count; i++)
		{
			RegressBonusReward val = sortedRegressBonusRewardConfigList[i];
			if (score < val.NeedScore)
			{
				break;
			}
		}
		RegressBonusReward val2;
		IRegressLevelProgressData value;
		if (i == count)
		{
			value = new IRegressLevelProgressData
			{
				Level = i,
				MaxLevel = count
			};
			val2 = sortedRegressBonusRewardConfigList[i - 1];
			value.CurScore = val2.NeedScore;
			val2 = sortedRegressBonusRewardConfigList[i - 1];
			value.NeedScore = val2.NeedScore;
			return value;
		}
		int num;
		if (i <= 0)
		{
			num = 0;
		}
		else
		{
			val2 = sortedRegressBonusRewardConfigList[i - 1];
			num = val2.NeedScore;
		}
		int num2 = num;
		value = new IRegressLevelProgressData
		{
			Level = i,
			MaxLevel = count,
			CurScore = score - num2
		};
		val2 = sortedRegressBonusRewardConfigList[i];
		value.NeedScore = val2.NeedScore - num2;
		return value;
	}

	public IRegressLevelProgressData GetCurLevelProgressData()
	{
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(20);
		IRegressLevelProgressData? regressLevelProgressData = GetLevelProgressDataByScore(commonItemCount);
		if (!regressLevelProgressData.HasValue)
		{
			regressLevelProgressData = new IRegressLevelProgressData
			{
				Level = 0,
				MaxLevel = 0,
				CurScore = 0,
				NeedScore = 0
			};
		}
		return regressLevelProgressData.Value;
	}

	public bool IsPayRewardUnlock()
	{
		RegressData? regressRawData = RegressRawData;
		if (regressRawData == null)
		{
			return false;
		}
		return regressRawData.PayRewardUnlock;
	}

	public int GetMaxLevel()
	{
		return GetSortedRegressBonusRewardConfigList().Count;
	}

	public void SetPayRewardUnlock(bool value)
	{
		if (RegressRawData != null)
		{
			RegressRawData.PayRewardUnlock = value;
		}
	}

	public void ResetBpPayButtonRedDot()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)68) as ServerStorageBoolean).Set(false);
	}

	public bool CheckBpPayButtonRedDot()
	{
		if (!IsActivityOpen())
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressBpPayButtonRedDotCheckedInPeriod, (EClientStorageSystemIdType)68);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)68) as ServerStorageBoolean).Get() != true;
	}

	public void SetBpPayButtonRedDotChecked()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)68) as ServerStorageBoolean).Set(true);
	}

	public void RefreshPrevBpExp()
	{
		PrevBpExpInternal = InventoryModel.Instance.GetCommonItemCount(20);
	}

	public IReadOnlyList<RegressBonusReward> GetSortedRegressBonusRewardConfigList()
	{
		if (SortedRegressBonusRewardConfigList == null || SortedRegressBonusRewardConfigList.Count == 0)
		{
			IReadOnlyList<RegressBonusReward> collection = ActivityRegressConfig.Instance.GetRegressBonusRewardConfigList(Grade) ?? new List<RegressBonusReward>();
			SortedRegressBonusRewardConfigList = new List<RegressBonusReward>(collection);
			SortedRegressBonusRewardConfigList.Sort((RegressBonusReward a, RegressBonusReward b) => a.NeedScore - b.NeedScore);
		}
		return SortedRegressBonusRewardConfigList;
	}
}
