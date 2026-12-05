using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class BeginnerCarnivalController : ActivityControllerBase
{
	public int ActivityId;

	private static BeginnerCarnivalController? _Instance;

	public static BeginnerCarnivalController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_NewPlayerCelebration";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new BeginnerCarnivalSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new BeginnerCarnivalData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalUnlockTipView);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23985, (Action<IMessage, CallbackStatus>)NewbieCarnivalTaskDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26302, (Action<IMessage, CallbackStatus>)NewbieCarnivalTaskJumpUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23985);
		Net.Instance.UnRegister((ENotifyMessageId)26302);
	}

	public void NewbieCarnivalTaskDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<ActivityTask> activityTasks = ((NewbieCarnivalTaskDataUpdateNotify)msg).ActivityTaskData.ActivityTasks;
		BeginnerCarnivalData beginnerCarnivalData = GetBeginnerCarnivalData();
		if (beginnerCarnivalData == null)
		{
			return;
		}
		foreach (ActivityTask item in activityTasks)
		{
			Nullable newbieCarnivalTask = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTask(item.Id);
			if (!newbieCarnivalTask.HasValue)
			{
				continue;
			}
			Dictionary<int, List<ActivityTask>> taskDataMap = beginnerCarnivalData.TaskDataMap;
			NewbieCarnivalTask value = newbieCarnivalTask.Value;
			if (!taskDataMap.TryGetValue(value.TaskType, out List<ActivityTask> value2) || value2 == null)
			{
				value2 = new List<ActivityTask>();
			}
			for (int i = 0; i < value2.Count; i++)
			{
				if (value2[i].Id == item.Id)
				{
					value2[i] = item;
					break;
				}
			}
			Dictionary<int, List<ActivityTask>> taskDataMap2 = beginnerCarnivalData.TaskDataMap;
			value = newbieCarnivalTask.Value;
			taskDataMap2[value.TaskType] = value2;
			EventSystem instance = EventSystem.Instance;
			value = newbieCarnivalTask.Value;
			instance.Emit(EEventName.RefreshBeginnerCarnivalTask, value.TaskType);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	public void NewbieCarnivalTaskJumpUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		NewbieCarnivalTaskJumpUpdateNotify val = (NewbieCarnivalTaskJumpUpdateNotify)msg;
		BeginnerCarnivalData beginnerCarnivalData = GetBeginnerCarnivalData();
		foreach (JumpTaskCondInfo jumpTaskCondInfo in val.JumpTaskCondInfos)
		{
			beginnerCarnivalData.JumpTaskMap[jumpTaskCondInfo.JumpTaskId] = new List<int>((IEnumerable<int>)jumpTaskCondInfo.ConditionGroupIds);
			EventSystem.Instance.Emit(EEventName.RefreshBeginnerCarnivalTask, jumpTaskCondInfo.JumpTaskId);
		}
	}

	public void NewbieCarnivalAwardRequest(int taskId)
	{
		NewbieCarnivalAwardRequest val = NewbieCarnivalAwardRequest.Create();
		val.ActivityId = ActivityId;
		val.Config = taskId;
		Net.Instance.Call((ERequestMessageId)27569, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			NewbieCarnivalAwardResponse val2 = (NewbieCarnivalAwardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19176);
				}
				BeginnerCarnivalData beginnerCarnivalData = GetBeginnerCarnivalData();
				if (beginnerCarnivalData != null)
				{
					foreach (KeyValuePair<int, List<ActivityTask>> item in beginnerCarnivalData.TaskDataMap)
					{
						int key = item.Key;
						List<ActivityTask> value = item.Value;
						for (int i = 0; i < value.Count; i++)
						{
							ActivityTask val3 = value[i];
							if (val3.Id == taskId)
							{
								val3.Status = (ActivityTaskState)2;
								value[i] = val3;
								EventSystem.Instance.Emit(EEventName.RefreshBeginnerCarnivalTask, key);
								break;
							}
						}
					}
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				}
			}
		}), 0);
	}

	public void NewbieCarnivalSwitchRoleRequest(int roleId)
	{
		NewbieCarnivalSwitchRoleRequest val = NewbieCarnivalSwitchRoleRequest.Create();
		val.ActivityId = ActivityId;
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)26924, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			NewbieCarnivalSwitchRoleResponse val2 = (NewbieCarnivalSwitchRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27062);
				}
				GetBeginnerCarnivalData().ChoseRoleId = roleId;
				EventSystem.Instance.Emit(EEventName.OnRefreshBeginnerCarnivalChoseRole);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}
		}), 0);
	}

	public BeginnerCarnivalData GetBeginnerCarnivalData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as BeginnerCarnivalData;
	}

	public static BeginnerCarnivalController GetOrCreateInstance()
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
		_Instance = new BeginnerCarnivalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BeginnerCarnivalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
