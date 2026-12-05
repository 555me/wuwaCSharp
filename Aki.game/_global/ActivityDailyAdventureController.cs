using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityDailyAdventureController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static ActivityDailyAdventureController? _Instance;

	public static ActivityDailyAdventureController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityDailyAdventure";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewDailyAdventure();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		CurrentActivityId = data.Id;
		return new ActivityDailyAdventureData();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28227, (Action<IMessage, CallbackStatus>)OnDailyAdventureTaskUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28227);
	}

	protected ActivityDailyAdventureData? GetDailyAdventureData()
	{
		return ActivityModel.Instance.GetActivityById(CurrentActivityId) as ActivityDailyAdventureData;
	}

	public int GetDefaultMapMarkId()
	{
		return GetDailyAdventureData()?.GetDefaultMapMarkId() ?? 0;
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		if (configId == 13)
		{
			ActivityDailyAdventureData dailyAdventureData = GetDailyAdventureData();
			if (dailyAdventureData != null)
			{
				dailyAdventureData.SetProgressPoint(count);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, dailyAdventureData.Id);
			}
		}
	}

	private void OnDailyAdventureTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		DailyAdventureTaskUpdateNotify val = (DailyAdventureTaskUpdateNotify)msg;
		ActivityDailyAdventureData dailyAdventureData = GetDailyAdventureData();
		if (dailyAdventureData == null)
		{
			return;
		}
		foreach (DailyAdventureActivityTask dailyAdventureActivityTask in val.DailyAdventureActivityTasks)
		{
			dailyAdventureData.SetTaskInfo(dailyAdventureActivityTask.Id, ActivityDailyAdventureDefine.RewardStateResolver[dailyAdventureActivityTask.Status], dailyAdventureActivityTask.Current);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, dailyAdventureData.Id);
	}

	public void RequestTaskReward(int id)
	{
		DailyAdventureTaskRewardRequest val = DailyAdventureTaskRewardRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)23720, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			DailyAdventureTaskRewardResponse val2 = (DailyAdventureTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17499);
				}
				else
				{
					ActivityDailyAdventureData dailyAdventureData = GetDailyAdventureData();
					if (dailyAdventureData != null)
					{
						dailyAdventureData.SetTaskInfo(id, ERewardState.FinishedAndClaimed);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, dailyAdventureData.Id);
					}
				}
			}
		}), 0);
	}

	public void RequestPointReward(int id)
	{
		DailyAdventurePtRewardRequest val = DailyAdventurePtRewardRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)24837, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			DailyAdventurePtRewardResponse val2 = (DailyAdventurePtRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17678);
				}
				else
				{
					ActivityDailyAdventureData dailyAdventureData = GetDailyAdventureData();
					if (dailyAdventureData != null)
					{
						dailyAdventureData.SetPointReward(id, hasTaken: true);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, dailyAdventureData.Id);
					}
				}
			}
		}), 0);
	}

	public static ActivityDailyAdventureController GetOrCreateInstance()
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
		_Instance = new ActivityDailyAdventureController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDailyAdventureController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
