using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityBlackCoastController : ActivityControllerBase
{
	private static ActivityBlackCoastController? _Instance;

	public static ActivityBlackCoastController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24214, (Action<IMessage, CallbackStatus>)StageUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24214);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		EUiViewName[] array = new EUiViewName[2]
		{
			EUiViewName.BlackCoastActivityMainView,
			EUiViewName.BlackCoastActivityTaskView
		};
		foreach (EUiViewName viewName in array)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityBlackCoast";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewBlackCoast();
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		List<ActivityBaseData> activityDataList = GetActivityDataList();
		if (activityDataList.Count == 0)
		{
			return;
		}
		foreach (ActivityBaseData item in activityDataList)
		{
			if ((item as ActivityBlackCoastData).GetProgressItemId == configId)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item.Id);
			}
		}
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityBlackCoastData();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipBlackCoastView);
	}

	private List<ActivityBaseData> GetActivityDataList()
	{
		return ActivityModel.Instance.GetCurrentActivitiesByType(25);
	}

	private void StageUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BlackCoastThemeStageUpdateNotify val = (BlackCoastThemeStageUpdateNotify)msg;
		foreach (ActivityBaseData activityData in GetActivityDataList())
		{
			(activityData as ActivityBlackCoastData).StageUpdate((IReadOnlyList<BlackCoastThemeStageInfo>)val.Stages);
		}
	}

	public void RequestDataProgressReward(int activityId, int[] ids)
	{
		BlackCoastThemeActiveRewardRequest val = BlackCoastThemeActiveRewardRequest.Create();
		val.ActivityId = activityId;
		val.ActiveRewardIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)17762, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BlackCoastThemeActiveRewardResponse val2 = (BlackCoastThemeActiveRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Error == 0)
				{
					foreach (ActivityBaseData activityData in GetActivityDataList())
					{
						(activityData as ActivityBlackCoastData).SetProgressRewardDataGot((IReadOnlyList<int>)val2.ActiveRewardedIds);
					}
					return;
				}
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 15194);
			}
		}), 0);
	}

	public void RequestTaskReward(int stageId, int taskId)
	{
		BlackCoastThemeTaskRewardRequest val = BlackCoastThemeTaskRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)24224, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BlackCoastThemeTaskRewardResponse val2 = (BlackCoastThemeTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Error == 0)
				{
					foreach (ActivityBaseData activityData in GetActivityDataList())
					{
						(activityData as ActivityBlackCoastData).SetTaskRewardGot(stageId, taskId);
					}
					return;
				}
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 15065);
			}
		}), 0);
	}

	public static ActivityBlackCoastController GetOrCreateInstance()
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
		_Instance = new ActivityBlackCoastController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityBlackCoastController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
