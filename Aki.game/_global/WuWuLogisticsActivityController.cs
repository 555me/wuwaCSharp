using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

public class WuWuLogisticsActivityController : ActivityControllerBase
{
	public int ActivityId;

	private static WuWuLogisticsActivityController? _Instance;

	public static WuWuLogisticsActivityController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16402, (Action<IMessage, CallbackStatus>)OnWuWuTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25162, (Action<IMessage, CallbackStatus>)OnThemeCeleWuWuTaskNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16402);
		Net.Instance.UnRegister((ENotifyMessageId)25162);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnUpdatePackData);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnUpdatePackData);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_WuwuLogisticsActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new WuWuLogisticsActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new WuWuLogisticsActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public WuWuLogisticsActivityData? GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as WuWuLogisticsActivityData;
	}

	private void OnWuWuTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WuWuTaskUpdateNotify val = (WuWuTaskUpdateNotify)msg;
		if (val != null && val.Task != null)
		{
			WuWuLogisticsActivityData activityData = GetActivityData();
			if (activityData != null)
			{
				activityData.UpdateTaskData(val.Task);
				EventSystem.Instance.Emit(EEventName.WuWuLogisticsTaskUpdate);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}
		}
	}

	private void OnThemeCeleWuWuTaskNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ThemeCeleWuWuTaskNotify val = (ThemeCeleWuWuTaskNotify)msg;
		if (val != null && val.Task != null)
		{
			WuWuLogisticsActivityData activityData = GetActivityData();
			if (activityData != null)
			{
				activityData.UpdateTaskData(val.Task);
				EventSystem.Instance.Emit(EEventName.WuWuLogisticsTaskUpdate);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}
		}
	}

	private void OnUpdatePackData()
	{
		WuWuLogisticsActivityData activityData = GetActivityData();
		if (activityData != null && activityData.HasFirstUnlockPack())
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.WuWuLogisticsMissionView))
			{
				activityData.SetFirstOpenFalse();
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}
		}
	}

	public void RequestTaskReward(List<int> taskIds)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		WuWuTaskRewardRequest val = new WuWuTaskRewardRequest();
		foreach (int taskId in taskIds)
		{
			val.Ids.Add(taskId);
		}
		Net.Instance.Call((ERequestMessageId)22373, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			WuWuTaskRewardResponse val2 = (WuWuTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15932);
				}
				else
				{
					WuWuLogisticsActivityData activityData = GetActivityData();
					if (activityData != null)
					{
						foreach (int taskId2 in taskIds)
						{
							WuWuTaskData taskById = activityData.GetTaskById(taskId2);
							if (taskById != null)
							{
								taskById.State = EWuWuTaskState.Taken;
							}
						}
						EventSystem.Instance.Emit(EEventName.WuWuLogisticsTaskUpdate);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
						EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, ActivityId);
					}
				}
			}
		}), 0);
	}

	public void RequestTaskPackageReward(int wrapId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		WuWuPackageRewardRequest val = new WuWuPackageRewardRequest();
		val.WrapId = wrapId;
		Net.Instance.Call((ERequestMessageId)24418, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			WuWuPackageRewardResponse val2 = (WuWuPackageRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25054);
				}
				else if (ActivityModel.Instance.GetActivityById(ActivityId) is WuWuLogisticsActivityData wuWuLogisticsActivityData)
				{
					WuWuTaskPackData taskPackById = wuWuLogisticsActivityData.GetTaskPackById(wrapId);
					if (taskPackById != null)
					{
						taskPackById.HadReward = true;
					}
					EventSystem.Instance.Emit(EEventName.WuWuLogisticsTaskUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
					EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, ActivityId);
				}
			}
		}), 0);
	}

	public static WuWuLogisticsActivityController GetOrCreateInstance()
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
		_Instance = new WuWuLogisticsActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WuWuLogisticsActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
