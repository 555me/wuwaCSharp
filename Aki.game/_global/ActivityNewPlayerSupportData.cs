using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

public class ActivityNewPlayerSupportData : ActivityBaseData
{
	private List<ActivityNewPlayerSupportTaskData> TaskDataList = new List<ActivityNewPlayerSupportTaskData>();

	private bool IsFirstShow;

	private bool IsAlreadyStartView;

	public int HaveFinishCarnivalRole;

	public bool AlreadyStartView
	{
		get
		{
			return IsAlreadyStartView;
		}
		set
		{
			IsAlreadyStartView = value;
		}
	}

	public bool IsActivityFirstShow => IsFirstShow;

	public int? CurUseTrialRoleId => TrialRoleModel.Instance.GetCurUseTrialRole(ETrialRoleType.NewbieSupportTrial)?.TrialRoleId;

	public TrialRoleGroupData? CurUseTrialRoleData => TrialRoleModel.Instance.GetCurUseTrialRole(ETrialRoleType.NewbieSupportTrial);

	protected override void OnInit(ActivityData data)
	{
		IsFirstShow = LocalStorage.GetPlayer(ELocalStoragePlayerKey.ActivityNewPlayerSupportFirstShow, defaultValue: false);
	}

	protected override void PhraseEx(ActivityData data)
	{
		NewPlayerSupportActivityData newPlayerSupportActivityData = data.NewPlayerSupportActivityData;
		if (newPlayerSupportActivityData != null)
		{
			ParseTrialRoles(newPlayerSupportActivityData.TrialRoleInfoList);
			ParseTaskInfos(newPlayerSupportActivityData.ConditionTasks);
			ParseCurUseTrialRole(newPlayerSupportActivityData.CurUseTrialRoleId, newPlayerSupportActivityData.CurUseRoleInfo);
			HaveFinishCarnivalRole = newPlayerSupportActivityData.NewPlayerPoolFinalGachaRoleId;
			CheckIsFirstShow();
			EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportInfoUpdate);
		}
	}

	private void ParseCurUseTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		if (RoleUtils.IsTrialRole(trialRoleId))
		{
			TrialRoleModel.Instance.SetCurUseTrialRole(trialRoleId, trialRoleInfo);
		}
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
		Dictionary<int, List<TrialRoleInfo>> dictionary = TrialRoleConfig.Instance?.GetTrialRoleAllConfigByType(ETrialRoleType.NewbieSupportTrial);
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

	private void ParseTaskInfos(RepeatedField<ConditionTask> tasks)
	{
		TaskDataList = new List<ActivityNewPlayerSupportTaskData>();
		UpdateTaskData(tasks);
	}

	private ActivityNewPlayerSupportTaskData GetOrCreateTaskData(int taskId)
	{
		ActivityNewPlayerSupportTaskData activityNewPlayerSupportTaskData = GetTaskData(taskId);
		if (activityNewPlayerSupportTaskData == null)
		{
			activityNewPlayerSupportTaskData = new ActivityNewPlayerSupportTaskData(taskId);
			TaskDataList.Add(activityNewPlayerSupportTaskData);
		}
		return activityNewPlayerSupportTaskData;
	}

	private int SortTaskData(ActivityNewPlayerSupportTaskData a, ActivityNewPlayerSupportTaskData b)
	{
		return a.Id - b.Id;
	}

	public List<ActivityNewPlayerSupportTaskData> GetTaskDataList()
	{
		TaskDataList.Sort(SortTaskData);
		return TaskDataList;
	}

	public ActivityNewPlayerSupportTaskData? GetTaskData(int id)
	{
		foreach (ActivityNewPlayerSupportTaskData taskData in TaskDataList)
		{
			if (taskData.Id == id)
			{
				return taskData;
			}
		}
		return null;
	}

	public List<int> GetCanReceiveTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (ActivityNewPlayerSupportTaskData taskData in TaskDataList)
		{
			if (taskData.CanReceiveReward())
			{
				list.Add(taskData.Id);
			}
		}
		return list;
	}

	public List<TrialRoleGroupData> GetTrialRoleList()
	{
		return TrialRoleModel.Instance.GetDataListByType(ETrialRoleType.NewbieSupportTrial);
	}

	public TrialRoleGroupData? GetTrialRoleByGroupId(int groupId)
	{
		return TrialRoleModel.Instance.GetDataByGroupId(groupId);
	}

	public void UpdateCurUseTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		TrialRoleModel.Instance.SetCurUseTrialRole(trialRoleId, trialRoleInfo);
	}

	public void UpdateTaskData(RepeatedField<ConditionTask> taskData)
	{
		foreach (ConditionTask taskDatum in taskData)
		{
			GetOrCreateTaskData(taskDatum.Id).Refresh(taskDatum);
		}
	}

	public void UpdateActivatedTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		TrialRoleModel.Instance.SetGroupTrialRoleId(trialRoleId, trialRoleInfo);
	}

	public string GetDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Activity value = LocalConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	public bool HasUnlockTrialRole()
	{
		foreach (TrialRoleGroupData trialRole in GetTrialRoleList())
		{
			if (trialRole.IsUnlocked())
			{
				return true;
			}
		}
		return false;
	}

	public int? GetFirstUnFinishMainQuestId()
	{
		return QuestNewModel.Instance.GetFirstShowQuestByType(1)?.Id;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsHasRewardRedPoint() && !IsTrialRoleUpgradeRedPoint() && !IsTrialRoleEntranceRedDot())
		{
			return IsAdventureEntranceRedDot();
		}
		return true;
	}

	public bool IsHasRewardRedPoint()
	{
		foreach (ActivityNewPlayerSupportTaskData taskData in TaskDataList)
		{
			if (taskData.CanReceiveReward())
			{
				return true;
			}
		}
		return false;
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

	public bool IsTrialRoleEntranceRedDot()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.NewPlayerSupportTrialRoleEntranceRedDot, defaultValue: false);
	}

	public bool IsAdventureEntranceRedDot()
	{
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ActivityRegressAdventureRedDotCheckedInPeriod, (EClientStorageSystemIdType)72);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)72) as ServerStorageBoolean).Get() != true;
	}

	public void SaveTrailRoleEntranceRedDot(bool value)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.NewPlayerSupportTrialRoleEntranceRedDot, value);
		EventSystem.Instance.Emit(EEventName.OnActivityNewPlayerSupportEntranceRedDotUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void CheckIsFirstShow()
	{
		bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.ActivityNewPlayerSupportFirstShow, defaultValue: false);
		bool player2 = LocalStorage.GetPlayer(ELocalStoragePlayerKey.ActivityNewPlayerSupportFirstShow, defaultValue: true);
		if (!((player == player2) ? new bool?(player) : ((bool?)null)).HasValue)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.ActivityNewPlayerSupportFirstShow, value: true);
		}
	}

	public void RecordActivityFirstShow()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.ActivityNewPlayerSupportFirstShow, value: false);
	}
}
