using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Google.Protobuf;

public class ActivityLongShanController : ActivityControllerBase
{
	private static ActivityLongShanController? _Instance;

	public static ActivityLongShanController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(13);
		List<ActivityLongShanData> list = new List<ActivityLongShanData>();
		foreach (ActivityBaseData item in activitiesByType)
		{
			list.Add((ActivityLongShanData)item);
		}
		foreach (ActivityLongShanData item2 in list)
		{
			if (item2.CheckIfInShowTime())
			{
				continue;
			}
			Nullable config = ConfigLongShanActivityConfigByActivityId.GetConfig(item2.Id, true);
			List<EUiViewName> list2 = new List<EUiViewName>();
			int? num;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				LongShanActivityConfig valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.Type;
			}
			foreach (EUiViewName item3 in num switch
			{
				2 => new List<EUiViewName>
				{
					EUiViewName.RoleGrowingMainView,
					EUiViewName.RoleGrowingTaskView
				}, 
				3 => new List<EUiViewName>
				{
					EUiViewName.SevenHillsMainView,
					EUiViewName.SevenHillsStageTaskView
				}, 
				4 => new List<EUiViewName>
				{
					EUiViewName.Theme26MainView,
					EUiViewName.Theme26StageTaskView
				}, 
				_ => new List<EUiViewName>
				{
					EUiViewName.Theme26MainView,
					EUiViewName.Theme26StageTaskView
				}, 
			})
			{
				if (UiManager.Instance.IsViewOpen(item3))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLongShanActivityConfigByActivityId.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			LongShanActivityConfig valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		switch (num)
		{
		case 1:
			return "UiItem_LongshanMain";
		case 2:
			return "UiItem_ActivityRoleGrowing";
		case 3:
			return "UiItem_QiQiuGuide";
		case 4:
			return "UiItem_ActivityThemeGuide26";
		default:
		{
			LongShanUiConfig activityUiConfig = GetActivityUiConfig(data.Id);
			return activityUiConfig.SubViewId;
		}
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLongShanActivityConfigByActivityId.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			LongShanActivityConfig valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		return num switch
		{
			1 => (ActivitySubViewBase)new ActivitySubViewLongShan(), 
			2 => new ActivitySubViewRoleGrowing(), 
			3 => new ActivitySubViewSevenHills(), 
			4 => new ActivitySubViewTheme26(), 
			_ => new ActivitySubViewTheme26(), 
		};
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityLongShanData();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLongShanActivityConfigByActivityId.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			LongShanActivityConfig valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		switch (num)
		{
		case 1:
			UiManager.Instance.OpenView(EUiViewName.LongShanUnlockView);
			break;
		case 3:
			UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipSevenHillsView);
			break;
		case 4:
			UiManager.Instance.OpenView(EUiViewName.Theme26UnlockTipView, data);
			break;
		default:
			UiManager.Instance.OpenView(EUiViewName.Theme26UnlockTipView, data);
			break;
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29364, (Action<IMessage, CallbackStatus>)OnStageUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29364);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private List<ActivityLongShanData> GetActivityDataList()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType(13);
		List<ActivityLongShanData> list = new List<ActivityLongShanData>();
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			list.Add((ActivityLongShanData)item);
		}
		return list;
	}

	public LongShanUiConfig GetActivityUiConfig(int activityId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		LongShanActivityConfig value = ConfigLongShanActivityConfigByActivityId.GetConfig(activityId, true).Value;
		return ConfigLongShanUiConfigById.GetConfig(value.Type, true).Value;
	}

	private void OnStageUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LongShanStageUpdateNotify val = (LongShanStageUpdateNotify)msg;
		foreach (ActivityLongShanData activityData in GetActivityDataList())
		{
			activityData.UpdateStage((IReadOnlyList<LongShanStageInfo>)val.Stages);
		}
	}

	public void ShowUnlockTip(int stageId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		LongShanStage value = ConfigLongShanStageById.GetConfig(stageId, true).Value;
		string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId);
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, new TableTextArgNew(conditionGroupHintText));
	}

	public void TakeTaskReward(int taskId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		LongShanTask value = ConfigLongShanTaskById.GetConfig(taskId, true).Value;
		int stageId = value.StageId;
		List<ActivityLongShanData> activityDataList = GetActivityDataList();
		List<int> list = new List<int>();
		for (int i = 0; i < activityDataList.Count; i++)
		{
			List<int> finishedAndUnclaimedTasksByStageId = activityDataList[i].GetFinishedAndUnclaimedTasksByStageId(stageId);
			if (finishedAndUnclaimedTasksByStageId.Count > 0)
			{
				list.AddRange(finishedAndUnclaimedTasksByStageId);
				break;
			}
		}
		Action<IMessage, CallbackStatus> action = (IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			LongShanTaskRewardResponse val2 = (LongShanTaskRewardResponse)msg;
			if (val2 != null && (int)val2.Error != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, (EResponseMessageId)25960);
			}
		};
		LongShanTaskRewardRequest val = LongShanTaskRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)list);
		Net.Instance.Call((ERequestMessageId)17943, (IMessage)(object)val, action, 0);
	}

	public void RequestScoreReward(int activityId, List<int> rewardIds)
	{
		LongShanScoreRewardRequest val = LongShanScoreRewardRequest.Create();
		val.ActivityId = activityId;
		val.Ids.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)22310, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			LongShanScoreRewardResponse val2 = (LongShanScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Error != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 19758);
				}
				else
				{
					(ActivityModel.Instance.GetActivityById(activityId) as ActivityLongShanData).UpdateScoreRewardStatus((IReadOnlyList<int>)val2.ScoreRewardedIds);
				}
			}
		}), 0);
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		List<ActivityLongShanData> activityDataList = GetActivityDataList();
		if (activityDataList.Count == 0)
		{
			return;
		}
		foreach (ActivityLongShanData item in activityDataList)
		{
			if (item.ScoreItemId == configId)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item.Id);
			}
		}
	}

	public static ActivityLongShanController GetOrCreateInstance()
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
		_Instance = new ActivityLongShanController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityLongShanController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
